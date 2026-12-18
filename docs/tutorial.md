# Tutorial: probar la API desde Swagger

Recorrido paso a paso por las funcionalidades principales, sin usar la terminal. Cómo arrancar la API y el resto de la documentación están en [SOLUCION.md](../SOLUCION.md).

Las capturas se hicieron con la API arrancada en Docker (`docker compose up --build`) y los datos iniciales. Con `dotnet run`, la dirección es `https://localhost:7139/swagger`.

## Paso 1. Abrir Swagger

Abre <http://localhost:8080/swagger>. Aparecen todos los endpoints agrupados por recurso: `Auth`, `Clients`, `HealthCheck` y `Products`.

Todos piden credenciales salvo `POST /auth/login` y `GET /HealthCheck/KeepAlive`. El candado de cada endpoint indica si ya estás autorizado.

![Swagger con el botón Authorize señalado](img/01-swagger.png)

## Paso 2. Autorizarse con la API key

Pulsa **Authorize**. Hay dos formas de identificarse y basta con una:

- **Bearer:** un token JWT, pensado para personas. Se explica en el [paso 9](#paso-9-alternativa-iniciar-sesión-con-jwt).
- **ApiKey:** una clave en la cabecera `X-Api-Key`, pensada para otros sistemas. Es la más rápida para probar.

Escribe `development-only-api-key` en **ApiKey** y pulsa su botón **Authorize**.

![Ventana de autorización con la API key escrita](img/02-api-key.png)

El bloque pasa a mostrar **Authorized**. Pulsa **Close**: a partir de aquí, Swagger envía la clave en cada petición.

![API key autorizada](img/03-autorizado.png)

## Paso 3. Listar los clientes

Despliega **GET /clients**, pulsa **Try it out** y después **Execute**.

La respuesta es un `200` con el cliente que existe al arrancar. Swagger también muestra el comando curl equivalente, y entre las cabeceras de la respuesta aparece el `x-correlation-id` que la API asigna a cada petición.

![Respuesta 200 con la lista de clientes](img/04-listar.png)

## Paso 4. Crear un cliente

Despliega **POST /clients**, pulsa **Try it out** y sustituye el cuerpo de ejemplo por:

```json
{
  "id": 2,
  "docType": "nif",
  "docNum": "87654321X",
  "email": "ada@sample.com",
  "givenName": "Ada",
  "familyName1": "Lovelace",
  "phone": "600600600"
}
```

![Cuerpo de la petición para crear un cliente](img/05-crear-peticion.png)

Pulsa **Execute**. La respuesta es un `201 Created`, con el cliente creado y la cabecera `location` apuntando a `/clients/2`.

![Respuesta 201 con el cliente creado](img/06-crear-201.png)

## Paso 5. Validación del NIF

En el mismo endpoint, cambia el cuerpo por un cliente con un NIF mal formado y vuelve a pulsar **Execute**:

```json
{
  "id": 3,
  "docType": "nif",
  "docNum": "1234",
  "email": "grace@sample.com",
  "givenName": "Grace",
  "familyName1": "Hopper",
  "phone": "600600601"
}
```

La respuesta es un `400`, en formato `application/problem+json`, que indica el campo que falla y por qué. El NIF debe tener 8 dígitos y 1 letra. Esta comprobación solo se aplica cuando `docType` es `nif`: los demás tipos de documento no se validan.

![Respuesta 400 por NIF mal formado](img/07-nif-400.png)

## Paso 6. Número de documento repetido

Prueba ahora con un `docNum` que ya existe, el `11223344E` del cliente inicial:

```json
{
  "id": 4,
  "docType": "nif",
  "docNum": "11223344E",
  "email": "alan@sample.com",
  "givenName": "Alan",
  "familyName1": "Turing",
  "phone": "600600602"
}
```

La respuesta es un `409 Conflict`: el formato es correcto, pero choca con un cliente existente. La misma comprobación se aplica al actualizar con **PUT /clients**.

![Respuesta 409 por documento repetido](img/08-duplicado-409.png)

## Paso 7. Consultar un cliente por id

Despliega **GET /clients/{id}**, pulsa **Try it out**, escribe `2` en `id` y pulsa **Execute**. La respuesta es un `200` con el cliente creado en el paso 4.

Con un id que no existe, por ejemplo `99`, la respuesta es un `404`.

![Respuesta 200 con el cliente 2](img/09-por-id.png)

## Paso 8. Productos

Los productos funcionan igual que los clientes. En **GET /products** aparece el producto inicial. La fecha `soldAt` usa el formato del enunciado, `yyyy-MM-dd HH:mm:ss`; al crear o modificar, también se acepta ISO 8601.

![Respuesta 200 con la lista de productos](img/10-productos.png)

## Paso 9. Alternativa: iniciar sesión con JWT

En lugar de la API key, puedes identificarte como usuario. Despliega **POST /auth/login**, que no necesita credenciales, pulsa **Try it out**, usa este cuerpo y pulsa **Execute**:

```json
{
  "username": "demo",
  "password": "Demo-Pass-2026"
}
```

La respuesta incluye el `accessToken`, que caduca en 3600 segundos (60 minutos).

![Respuesta 200 con el token de acceso](img/11-login-jwt.png)

Para usarlo:

1. Pulsa **Authorize**.
2. Si autorizaste la API key en el paso 2, pulsa **Logout** en su bloque: cuando llegan las dos credenciales, la API usa la API key.
3. Pega el token en **Bearer** sin escribir `Bearer` delante, porque Swagger lo añade.
4. Pulsa **Authorize**.

Con una contraseña incorrecta, el login responde `401` con el mismo mensaje exista o no el usuario.

## Notas

- Los datos se guardan en memoria: al reiniciar la API vuelven a los iniciales.
- Las credenciales de este tutorial solo existen en el entorno `Development`.
