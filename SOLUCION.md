# Solución

API de clientes y productos con autenticación, caché, tests, contenedores, CI/CD y manifiestos de Kubernetes. El enunciado original está en [README.md](README.md).

## Cómo ejecutarla

Con Docker, sin instalar .NET:

```sh
docker compose up --build
```

Swagger queda en <http://localhost:8080/swagger>. Si el puerto está ocupado, se cambia con la variable `API_PORT`.

Con el SDK de .NET 10 o superior:

```sh
dotnet run --project Carglass.TechnicalAssessment.Backend.Api
```

Swagger queda en <https://localhost:7139/swagger>.

### Credenciales de desarrollo

Todos los endpoints exigen credenciales, salvo `POST /auth/login` y `GET /HealthCheck/KeepAlive`. Sirve cualquiera de las dos opciones, también desde el botón *Authorize* de Swagger:

| Opción | Uso |
|---|---|
| API key | Cabecera `X-Api-Key: development-only-api-key` |
| JWT | `POST /auth/login` con `{"username":"demo","password":"Demo-Pass-2026"}` y cabecera `Authorization: Bearer <token>` |

Solo son válidas en el entorno `Development`. En cualquier otro, la API no arranca si falta la clave de firma.

## Endpoints

| Método | Ruta | Respuestas |
|---|---|---|
| GET | `/clients`, `/products` | 200 |
| GET | `/clients/{id}`, `/products/{id}` | 200, 404 |
| POST | `/clients`, `/products` | 201, 400, 409 |
| PUT | `/clients`, `/products` | 200, 400, 404 (409 en clientes) |
| DELETE | `/clients`, `/products` (id en el body) | 200, 404 |
| POST | `/auth/login` | 200, 400, 401 |
| GET | `/HealthCheck/KeepAlive` | 200 |

Los errores siguen el formato `application/problem+json`.

## Tests

```sh
dotnet test
docker compose run --rm --build tests
```

- **Unitarios:** servicios con dobles, validadores, repositorio, mapeos, caché, serialización y middlewares.
- **Integración:** la API completa en memoria, desde el endpoint hasta el repositorio, incluidos los JSON del enunciado, la autenticación y las altas simultáneas.

Cada funcionalidad se ha desarrollado partiendo de tests en rojo, como refleja el historial de commits.

## Diseño

| Patrón | Dónde | Motivo |
|---|---|---|
| Repository | `ICrudRepository`, `IClientRepository` | Los servicios dependen de abstracciones |
| Template Method | `CrudAppService` | El flujo del CRUD es común; cada entidad añade solo sus reglas |
| Decorator | `CrudAppServiceCacheDecorator` | La caché no toca la lógica de negocio |
| Strategy | `IDocumentValidationStrategy`, `NifValidationStrategy` | Cada tipo de documento tiene su validación; los tipos sin estrategia, como NIE o CIF, no se comprueban |
| Observer | `IDomainEventPublisher`, `IDomainEventHandler<T>`, `EntityChangeLogHandler<T>` | Las altas, modificaciones y bajas publican un evento; los efectos secundarios se suscriben sin tocar el servicio |
| Builder | `ClientBuilder`, `ProductBuilder` (tests) | Datos de prueba válidos por defecto; cada test indica solo lo que le importa |
| Middleware | `ExceptionHandlingMiddleware`, `RequestLoggingMiddleware` | Errores y trazas en un único punto, con `X-Correlation-Id` |

Añadir una entidad no requiere registrar su repositorio, servicio ni validador: se localizan por convención. Solo se declara el decorador si se quiere caché. Del mismo modo, un tipo de documento nuevo solo necesita su clase de estrategia, y un efecto secundario nuevo, su handler.

Si un handler falla, el error se registra y la operación no se deshace: el cambio ya está guardado y los efectos secundarios no deben anularlo.

## Decisiones

- **`DocNum` único también al actualizar.** El enunciado solo menciona la inserción, pero sin esta comprobación la regla se podría saltar con un PUT. No distingue mayúsculas.
- **Solo se valida el formato del NIF, no su letra de control.** Es lo que pide el enunciado, y la letra de su propio ejemplo (`11223344E`) no es la que corresponde.
- **`soldAt` usa `yyyy-MM-dd HH:mm:ss`**, como en el enunciado. También se acepta ISO 8601 en la entrada.
- **Los repositorios son singleton**, porque los datos viven en memoria.
- **La comprobación y la escritura son atómicas** dentro del proceso. Con una base de datos, lo garantizaría un índice único.
- **La API mantiene `net6.0`**, el framework del template, y puede ejecutarse sobre runtimes posteriores. La imagen usa el runtime de .NET 10. Los tests apuntan a `net10.0`.

## Código mejorable del template

- `ClientAppService` dependía de la clase concreta `ClientIMRepository`, lo que incumplía la inversión de dependencias. **Corregido.**
- Se lanzaba `Exception` genérica, que acababa en un 500. **Corregido** con excepciones propias.
- La interfaz `ICrudAppService` estaba en un archivo llamado `ICrudRepository.cs`. **Corregido.**
- El validador de clientes hablaba del "Id del producto". **Corregido.**
- Un id inexistente respondía 204 en lugar de 404. **Corregido.**
- `DELETE` recibe la entidad en el body y `PUT` no lleva el id en la ruta. Se mantiene para respetar el contrato; lo habitual sería `/clients/{id}`.
- `GetById(params object[] keyValues)` pierde el tipado de la clave. Se mantiene; una interfaz `ICrudRepository<TEntity, TKey>` sería más segura.
- .NET 6 está fuera de soporte. Convendría migrar la API a una versión LTS vigente.
- AutoMapper 12.0.1 tiene vulnerabilidades conocidas y las versiones recientes usan licencia comercial. Con mapeos tan sencillos, la alternativa sería hacerlos a mano.

## CI/CD

- **`ci.yml`**, en cada push a `main` y en cada pull request: compila, ejecuta los tests con cobertura, construye la imagen, hace una prueba de humo y valida los manifiestos.
- **`cd.yml`**, al publicar un tag `vX.Y.Z`: repite el CI y publica la imagen en GitHub Container Registry. Solo despliega si existen la variable `DEPLOY_ENABLED=true` y el secreto `KUBE_CONFIG`.

## Kubernetes

```sh
cp k8s/secret.example.yaml k8s/secret.local.yaml
kubectl apply -f k8s/namespace.yaml
kubectl apply -f k8s/secret.local.yaml
kubectl apply -k k8s
```

Antes hay que rellenar `secret.local.yaml`, que git ignora, y ajustar el dominio en `ingress.yaml` y la imagen en `kustomization.yaml`. `PasswordHash` es el resultado de `PasswordHasher` de ASP.NET Core Identity.

Se despliega **una sola réplica** a propósito: con los datos en memoria, cada réplica tendría los suyos. Por el mismo motivo, los datos se pierden al reiniciar.

## Despliegue en Azure

1. Imagen en Azure Container Registry, publicada desde GitHub Actions con identidad federada, sin contraseñas guardadas.
2. Ejecución en Azure Container Apps, suficiente para una única API. AKS, con estos mismos manifiestos, tendría sentido si ya existe un clúster.
3. Secretos en Key Vault, leídos mediante identidad administrada.
4. Azure SQL en lugar de los repositorios en memoria y Azure Cache for Redis en lugar de la caché local. A partir de ahí se podría escalar a varias réplicas.
5. Trazas en Application Insights y alertas sobre `KeepAlive`.

## Siguientes pasos

- Persistencia real.
- Límite de intentos en el login.
- Proveedor de identidad externo en lugar de usuarios en configuración.
