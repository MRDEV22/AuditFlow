# Inicio rápido en español

Este repositorio contiene ocho ejercicios independientes sobre una API existente de auditoría en .NET 8. El material del ejercicio está en inglés para que practiques exactamente el tipo de comunicación esperada durante la entrevista.

## Cómo practicar cada laboratorio

```bash
dotnet restore
dotnet build AuditFlow.InterviewLabs.sln
dotnet test AuditFlow.InterviewLabs.sln
git switch -c practice/lab-01
```

Después:

1. Abre únicamente `labs/01-missing-reviewer/LAB.md`.
2. Inicia el cronómetro.
3. Explica en inglés lo que vas descubriendo.
4. Pide a Codex primero un análisis y plan sin modificar archivos.
5. Implementa el cambio mínimo, agrega pruebas y ejecuta `git diff`.
6. Evalúate con `RUBRIC.md`.

Para comenzar otro laboratorio desde el estado original:

```bash
git switch main
git switch -c practice/lab-02
```

Los datos se almacenan en memoria para evitar una instalación de base de datos. Aun así, el diseño conserva límites similares a repositorios EF Core, clientes HTTP, autorización, concurrencia y proveedores de IA.
