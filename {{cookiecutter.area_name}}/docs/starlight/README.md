# {{cookiecutter.area_name}} docs site

This folder renders the Markdown in `docs/site` with [Starlight](https://starlight.astro.build/). Edit the pages there.

You need Node 22.23.4 or later.

```
cd docs/starlight
npm ci
npm run dev      # http://localhost:4321, reloads as you edit
npm run build    # also fails on a broken link
```

## Add a page

Add a Markdown file under `docs/site`. The build fails without a `title` and a `description`.

```yaml
---
title: My page
description: One sentence that says what the page answers.
parent: Guides   # optional: the title of the parent page
nav_order: 5
---
```

The sidebar comes from these fields. Restart `npm run dev` after you change them.
