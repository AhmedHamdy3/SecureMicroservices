# Secure Microservices with OAuth 2.0 and OpenID Connect

SecureMicroservices is a learning project that demonstrates how to secure an ASP.NET Core microservices application with OAuth 2.0, OpenID Connect, Duende IdentityServer, JWT bearer tokens, role-based authorization, and an Ocelot API Gateway.

The solution contains an MVC application that signs users in through IdentityServer, obtains an access token, and uses that token to call a protected Movies API through the gateway.


## What this project demonstrates

- OpenID Connect sign-in for an ASP.NET Core MVC application
- OAuth 2.0 access tokens for a protected API
- ID tokens, access tokens, claims, scopes, and audiences
- ASP.NET Core Identity backed by SQL Server LocalDB
- Persistent IdentityServer configuration and operational data
- Cookie authentication in the MVC client
- JWT bearer authentication in the gateway and API
- Role-based read/write authorization
- Forwarding bearer tokens through an Ocelot API Gateway
- Calling the UserInfo endpoint
- Inspecting decoded ID and access tokens during development

## Projects

| Project | Responsibility |
|---|---|
| `IdentityServer` | Authenticates users, issues tokens, exposes UserInfo, and persists identity/configuration/operational data |
| `Movies.Client` | MVC application that signs users in and calls the protected Movies API |
| `ApiGateway` | Ocelot gateway that validates bearer tokens and forwards movie requests |
| `Movies.API` | Protected CRUD API with role-based authorization |

## Authentication flow

1. A user opens a protected page in `Movies.Client`.
2. The MVC client redirects the browser to IdentityServer.
3. IdentityServer authenticates the user and returns an authorization response.
4. The MVC client validates the ID token, obtains an access token, and creates a local authentication cookie.
5. When the client calls the Movies API, its delegating handler attaches the access token:

   ```http
   Authorization: Bearer <access-token>
   ```

6. The request goes to the Ocelot gateway.
7. The gateway validates the token and forwards it to `Movies.API`.
8. The API validates the token audience and applies its authorization policies.
