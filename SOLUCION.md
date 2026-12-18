# Guía del proyecto

Una API REST de clientes y productos construida sobre el template de la prueba. Esta guía explica cómo arrancarla, cómo probarla y qué decisiones se tomaron. El enunciado original está en [README.md](README.md).

## Resumen de la implementación

| Petición | Estado |
|---|---|
| Recuperar el CRUD de clientes | Hecho |
| `DocNum` único | Hecho, al crear y también al actualizar |
| Validar el formato del NIF con regex, solo cuando `DocType` es `nif` | Hecho |
| Inversión de dependencias en `ClientAppService` | Hecho |
| Renombrar variables | Hecho |
| CRUD de productos | Hecho |
| `GET /HealthCheck/KeepAlive` | Hecho |
| Extra: tests | 156: 112 unitarios y 44 de integración |
| Extra: validadores registrados de forma genérica | Hecho, en `Dtos/Module.cs` |
| Extra: código mejorable | Ver [Código mejorable del template](#código-mejorable-del-template) |

Además de lo que pide el enunciado: autenticación con JWT o API key, Swagger, errores con formato estándar, caché, Docker, CI/CD con GitHub Actions y manifiestos de Kubernetes.

## Arrancar la API

### Con Docker (recomendada)

No hace falta instalar .NET.

```sh
docker compose up --build
```

- Swagger: <http://localhost:8080/swagger>
- Si el puerto 8080 está ocupado: `API_PORT=9090 docker compose up --build`

### Con .NET

Requiere el SDK de .NET 10 o superior.

```sh
dotnet run --project Carglass.TechnicalAssessment.Backend.Api
```

- Swagger: <https://localhost:7139/swagger>, o <http://localhost:5118/swagger>

En ambos casos la API arranca en el entorno `Development`, que incluye credenciales de prueba y Swagger.

## Probarla

Para un recorrido paso a paso desde Swagger, con capturas, consulta el [tutorial](docs/tutorial.md). Este apartado resume lo necesario y añade los mismos pasos con curl.

### Credenciales

Todos los endpoints piden credenciales, salvo el login y el HealthCheck. Sirve cualquiera de estas dos opciones:

| Opción | Cómo |
|---|---|
| API key | Cabecera `X-Api-Key: development-only-api-key` |
| JWT | `POST /auth/login` con usuario `demo` y contraseña `Demo-Pass-2026`; después, cabecera `Authorization: Bearer <token>` |

En Swagger, pulsa **Authorize** e introduce la API key o el token.

Estas credenciales solo existen en `Development`. En cualquier otro entorno hay que configurarlas, y la API no arranca si falta la clave de firma de los tokens.

### Datos iniciales

Los datos viven en memoria y se pierden al reiniciar. Al arrancar existen:

- El cliente `1`, con NIF `11223344E`.
- El producto `1111111`.

### Recorrido con curl

Los ejemplos usan la dirección de Docker. Con `dotnet run`, cambia `http://localhost:8080` por `https://localhost:7139`: el puerto HTTP redirige a HTTPS y curl no sigue la redirección. Si el certificado de desarrollo no es de confianza, ejecuta `dotnet dev-certs https --trust` o añade `-k` a curl.

```sh
# 1. La API responde, sin credenciales
curl http://localhost:8080/HealthCheck/KeepAlive

# 2. Sin credenciales: 401
curl -i http://localhost:8080/clients

# 3. Obtener un token
curl -X POST http://localhost:8080/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"demo","password":"Demo-Pass-2026"}'

# 4. Listar clientes con el token
curl http://localhost:8080/clients -H "Authorization: Bearer <token>"

# 5. Crear un cliente con la API key: 201
curl -i -X POST http://localhost:8080/clients \
  -H "X-Api-Key: development-only-api-key" -H "Content-Type: application/json" \
  -d '{"id":2,"docType":"nif","docNum":"87654321X","email":"ada@sample.com","givenName":"Ada","familyName1":"Lovelace","phone":"600600600"}'

# 6. NIF mal formado: 400
curl -X POST http://localhost:8080/clients \
  -H "X-Api-Key: development-only-api-key" -H "Content-Type: application/json" \
  -d '{"id":3,"docType":"nif","docNum":"1234","email":"a@sample.com"}'

# 7. DocNum que ya existe: 409
curl -i -X POST http://localhost:8080/clients \
  -H "X-Api-Key: development-only-api-key" -H "Content-Type: application/json" \
  -d '{"id":4,"docType":"nif","docNum":"11223344E","email":"b@sample.com"}'
```

Los errores siguen el estándar `application/problem+json` e indican el campo que falla:

```json
{
  "title": "El cliente especificado no cumple los requisitos de validación.",
  "status": 400,
  "errors": { "DocNum": ["El NIF debe estar formado por 8 dígitos y 1 letra."] }
}
```

### Endpoints

| Método | Ruta | Respuestas |
|---|---|---|
| GET | `/clients`, `/products` | 200 |
| GET | `/clients/{id}`, `/products/{id}` | 200, 404 |
| POST | `/clients`, `/products` | 201, 400, 409 |
| PUT | `/clients`, `/products` | 200, 400, 404; 409 en clientes |
| DELETE | `/clients`, `/products`, con la entidad en el body | 200, 404 |
| POST | `/auth/login` | 200, 400, 401 |
| GET | `/HealthCheck/KeepAlive` | 200 |

En los productos, `soldAt` usa el formato del enunciado, `yyyy-MM-dd HH:mm:ss`. También se acepta ISO 8601 al enviar datos.

## Ejecutar los tests

```sh
dotnet test
```

O sin instalar .NET:

```sh
docker compose run --rm --build tests
```

| Tipo | Qué cubren |
|---|---|
| Unitarios (112) | Servicios con dobles de NSubstitute, validadores, estrategias de documento, eventos, repositorio, mapeos, caché, fechas y middlewares |
| Integración (44) | La API completa en memoria con `WebApplicationFactory`: desde la petición HTTP hasta el repositorio, incluidos los JSON del enunciado, la autenticación y 30 altas simultáneas con el mismo documento |

Las funcionalidades se desarrollaron escribiendo antes los tests: en el historial, cada commit `feat:` va precedido de un commit `test:` con sus tests.

## Estructura

Se mantienen las capas del template:

| Proyecto | Responsabilidad |
|---|---|
| `Api` | HTTP: controllers, autenticación, middlewares y Swagger |
| `BL` | Reglas de negocio: servicios, excepciones, mapeos, caché y eventos |
| `DL` | Acceso a datos: repositorios en memoria |
| `Dtos` | Contratos de entrada y salida, con sus validadores |
| `Entities` | Entidades internas |
| `tests/` | Tests unitarios y de integración |

Recorrido de un `POST /clients`: middleware de logging, middleware de errores, autenticación, `ClientsController`, decorador de caché, validación del DTO, comprobación de Id y `DocNum` libres, guardado, publicación del evento `EntityCreated`.

## Decisiones

### Funcionalidad

- **`DocNum` único también al actualizar.** El enunciado lo pide al crear, pero sin comprobarlo en el PUT la regla se podría saltar. No distingue mayúsculas.
- **Solo se valida el formato del NIF, no la letra de control.** Es lo que se pide en el enunciado, y la letra de su propio ejemplo, `11223344E`, no es la correcta.
- **Códigos HTTP con significado:** 400 para datos no válidos, 404 para un id inexistente y 409 para un duplicado. El template devolvía 500 o 204.
- **La comprobación de duplicados y el guardado son atómicos** dentro del proceso. Con una base de datos lo garantizaría un índice único.
- **Se mantiene el contrato de rutas del template:** `DELETE` con la entidad en el body y `PUT` sin id en la ruta, para no romper a posibles consumidores.

### Diseño

| Patrón | Dónde | Para qué |
|---|---|---|
| Repository | `ICrudRepository`, `IClientRepository` | Los servicios dependen de interfaces, no de la memoria |
| Template Method | `CrudAppService` | Clientes y productos comparten el flujo del CRUD; cada uno añade sus reglas |
| Decorator | `CrudAppServiceCacheDecorator` | La caché se añade sin tocar la lógica de negocio |
| Strategy | `IDocumentValidationStrategy`, `NifValidationStrategy` | Una validación por tipo de documento; los tipos sin estrategia, como NIE o CIF, no se comprueban |
| Observer | `IDomainEventPublisher`, `EntityChangeLogHandler<T>` | Las escrituras publican un evento y los efectos secundarios se suscriben a él |
| Builder | `ClientBuilder`, `ProductBuilder`, en los tests | Datos de prueba válidos por defecto |

Los repositorios, servicios, validadores y estrategias se registran por convención: añadir una entidad o un tipo de documento no requiere tocar la configuración de dependencias.

### Seguridad

- **Cerrado por defecto:** un endpoint nuevo exige credenciales aunque se olvide `[Authorize]`.
- JWT para personas y API key para otros sistemas.
- Contraseñas guardadas con el hash de ASP.NET Core Identity y API keys comparadas en tiempo constante.
- El login responde igual exista o no el usuario.
- Fuera de `Development` no hay credenciales por defecto.

### Logging

| Qué se registra | Nivel |
|---|---|
| Cada petición: método, ruta, código de respuesta y duración | Information |
| Altas, modificaciones y bajas, con el tipo de entidad y el id, a través de los eventos de dominio | Information |
| Emisión de tokens | Information |
| Peticiones rechazadas: datos no válidos, credenciales incorrectas, recurso inexistente o conflicto | Warning |
| Errores no controlados, con el detalle completo; el cliente solo recibe un mensaje genérico | Error |

- Cada petición lleva un `X-Correlation-Id`, que se devuelve en la respuesta. Si el cliente envía uno válido, se reutiliza; si contiene caracteres no permitidos, se genera otro, para que no se pueda inyectar texto en los logs.
- Fuera de `Development`, los logs se escriben en JSON, con hora UTC y el `CorrelationId` en cada traza, listos para una plataforma de logs. En `Development` se muestran como texto simple, sin el identificador.
- No se registran emails ni números de documento.

### Caché

Las lecturas se guardan 60 segundos y cualquier escritura invalida las de su entidad. Hoy no acelera nada, porque los datos ya están en memoria; muestra cómo se integraría con una base de datos real.

### Plataforma

La API mantiene `net6.0`, el framework del template, y se ejecuta sobre runtimes posteriores. La imagen Docker usa el runtime de .NET 10, y los tests apuntan a `net10.0` porque el paquete de pruebas de .NET 6 falla sobre ese runtime.

## Código mejorable del template

| Problema | Estado |
|---|---|
| `ClientAppService` dependía de la clase concreta `ClientIMRepository` | Corregido |
| `ClientAppService` tenía un constructor vacío y `DL/Module.cs` no registraba ningún repositorio, así que la inyección de dependencias no funcionaba | Corregido |
| `Create` no validaba el DTO | Corregido: crear y actualizar validan antes de consultar el repositorio |
| Los errores de validación se juntaban en un único texto | Corregido: se devuelve el error de cada campo |
| Los validadores se registraban uno a uno en `Dtos/Module.cs` | Corregido: se registran de forma genérica |
| Se lanzaba `Exception` genérica, que acababa en un 500 | Corregido, con excepciones propias |
| La interfaz `ICrudAppService` estaba en un archivo llamado `ICrudRepository.cs` | Corregido |
| El validador de clientes hablaba del «Id del producto» | Corregido |
| Un id inexistente respondía 204 en lugar de 404 | Corregido |
| `DELETE` con body y `PUT` sin id en la ruta | Se mantiene por compatibilidad; lo habitual sería `/clients/{id}` |
| `GetById(params object[] keyValues)` pierde el tipado de la clave | Se mantiene; una interfaz `ICrudRepository<TEntity, TKey>` sería más segura |
| .NET 6 está fuera de soporte | Se mantiene; conviene migrar a una versión LTS vigente |
| AutoMapper 12.0.1 tiene vulnerabilidades conocidas, y las versiones nuevas usan licencia comercial | Se mantiene; con mapeos tan sencillos se podrían escribir a mano |

## Limitaciones

- Los datos están en memoria: se pierden al reiniciar y solo admiten una instancia de la API.
- El login no limita los intentos fallidos.
- Los usuarios están en la configuración, no en un proveedor de identidad.

## Despliegue

### CI/CD

- **`.github/workflows/ci.yml`**, en cada push a `main` y en cada pull request: compila, pasa los tests con cobertura, construye la imagen, comprueba que responde y valida los manifiestos de Kubernetes.
- **`.github/workflows/cd.yml`**, al publicar un tag `vX.Y.Z`: repite el CI y publica la imagen en GitHub Container Registry. Solo despliega si existen la variable `DEPLOY_ENABLED=true` y el secreto `KUBE_CONFIG`.

El CI se ejecuta en GitHub Actions y pasa sus tres trabajos: `test`, `container` y `manifests`. El estado actual está en la [pestaña Actions](https://github.com/freddy02/BackendTechnicalAssessment/actions/workflows/ci.yml). El CD aún no se ha lanzado, porque no se ha publicado ningún tag.

![Ejecución del CI en GitHub Actions con los tres trabajos en verde](docs/img/ci-github-actions.png)

### Kubernetes

```sh
cp k8s/secret.example.yaml k8s/secret.local.yaml
kubectl apply -f k8s/namespace.yaml
kubectl apply -f k8s/secret.local.yaml
kubectl apply -k k8s
```

Antes hay que rellenar `secret.local.yaml`, que git ignora, y ajustar el dominio en `ingress.yaml` y la imagen en `kustomization.yaml`. `PasswordHash` se genera con `PasswordHasher` de ASP.NET Core Identity.

Se despliega una sola réplica a propósito: con los datos en memoria, cada réplica tendría los suyos.
