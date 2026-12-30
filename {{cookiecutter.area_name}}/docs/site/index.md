---
title: "{{cookiecutter.area_name}}"
description: "What {{cookiecutter.area_name}} does, how to run it, and where to look next."
nav_order: 1
tableOfContents: false
hero:
  title: "{{cookiecutter.area_name}}"
  tagline: "TODO: one line on what {{cookiecutter.area_name}} does and for whom."
  image:
    alt: Hyperbee logo
    light: ../starlight/src/assets/hyperbee-light.svg
    dark: ../starlight/src/assets/hyperbee-dark.svg
  actions:
    - text: How it fits together
      link: architecture.html
      icon: right-arrow
---

## Run it

You need the .NET 10 SDK and Docker.

```bash
dotnet run --project LocalHost
```

This starts the database, runs the migrations, and then starts the API. The console prints the address of the Aspire dashboard.

## Read next

- [Architecture](architecture.html): the projects, and what happens to a request.
- [Add a command](guides/add-a-command.html): the steps for a new operation.
- [Add a domain](guides/add-a-domain.html): the steps for a new part of the business.
