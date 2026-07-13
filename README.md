# ASP.NET Core JWT Authentication & Authorization

A production-inspired ASP.NET Core Web API that demonstrates secure user authentication and authorization using JSON Web Tokens (JWT). This project is built from scratch to showcase the complete authentication lifecycle, starting with user registration and login and progressing to advanced features such as Refresh Tokens and Refresh Token Rotation.

## Features

### Authentication

* User Registration
* User Login
* Password Hashing
* JWT Access Token Generation
* JWT Validation
* Claims-Based Authentication

### Authorization

* Role-Based Authorization
* Protected API Endpoints
* Multiple Role Support
* `[Authorize]` and `[AllowAnonymous]` Implementation

### Refresh Token System

* Refresh Token Generation
* Secure Refresh Token Storage in SQL Server
* Refresh Token Validation
* Refresh Token Expiration
* Refresh Token Revocation

### Refresh Token Rotation

* Single-use Refresh Tokens
* Automatic Refresh Token Rotation
* Revocation of Previously Used Refresh Tokens
* Token Replacement Tracking
* Enhanced Security Against Stolen Refresh Tokens

### Product Management

* Protected Product CRUD APIs
* Role-Based Access Control
* Entity Framework Core Integration
* SQL Server Database

## Tech Stack

* ASP.NET Core Web API
* C#
* Entity Framework Core
* SQL Server
* JWT Bearer Authentication
* ASP.NET Core Identity Concepts
* RESTful APIs

## Learning Objectives

This project was developed as a complete learning journey covering authentication and authorization in ASP.NET Core, including:

* Understanding HTTP, HTTPS, Cookies, Sessions, and REST APIs
* Stateless Authentication using JWT
* JWT Structure (Header, Payload, Signature)
* HMAC (HS256) Signing Algorithm
* Access Tokens
* Refresh Tokens
* Refresh Token Rotation
* Claims and Roles
* Authentication Middleware
* Authorization Policies
* Secure API Development
* Database Design for Authentication

## API Endpoints

### Authentication

* `POST /api/auth/register`
* `POST /api/auth/login`
* `POST /api/auth/refresh`

### Products

* `GET /api/product`
* `GET /api/product/{id}`
* `POST /api/product`
* `PUT /api/product/{id}`
* `DELETE /api/product/{id}`

## Authentication Flow

```text
User Registration
        │
        ▼
Store User in Database
        │
        ▼
User Login
        │
        ▼
Validate Credentials
        │
        ▼
Generate Access Token
Generate Refresh Token
        │
        ▼
Store Refresh Token
        │
        ▼
Return Tokens to Client
        │
        ▼
Access Protected APIs
        │
        ▼
Access Token Expires
        │
        ▼
Use Refresh Token
        │
        ▼
Generate New Access Token
Generate New Refresh Token
        │
        ▼
Revoke Old Refresh Token
        │
        ▼
Continue Access Without Logging In Again
```

## Key Concepts Demonstrated

* Secure JWT Authentication
* Role-Based Authorization
* Claims-Based Identity
* Entity Framework Core Relationships
* Refresh Token Rotation
* Token Revocation
* REST API Security Best Practices

## Future Improvements

* Refresh Token Reuse Detection
* Logout from Current Device
* Logout from All Devices
* Email Verification
* Password Reset
* Account Lockout After Multiple Failed Login Attempts
* OAuth 2.0 Integration (Google/Microsoft)
* OpenID Connect (OIDC)
* ASP.NET Core Identity Integration

## Project Goal

The primary goal of this project is to build a strong understanding of modern authentication and authorization techniques in ASP.NET Core by implementing every major feature step by step, from basic JWT authentication to advanced refresh token rotation, following practices commonly used in production applications.
