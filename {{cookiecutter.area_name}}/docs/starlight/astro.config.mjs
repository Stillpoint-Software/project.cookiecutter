import { defineConfig } from 'astro/config';
import starlight from '@astrojs/starlight';
import { fileURLToPath } from 'node:url';
import { sidebarFromFrontMatter } from './sidebar.mjs';

const content = fileURLToPath(new URL('../site', import.meta.url));

// GitHub Actions sets GITHUB_REPOSITORY. The docs workflow sets the other two.
const { GITHUB_REPOSITORY: repository, DOCS_SITE: site, DOCS_BASE: base = '/' } = process.env;

export default defineConfig({
  site,
  base,
  // Emit page.html rather than page/index.html.
  build: { format: 'file' },
  integrations: [
    starlight({
      title: '{{cookiecutter.area_name}}',
      description: 'Documentation for {{cookiecutter.area_name}}.',
      logo: { light: './src/assets/hyperbee-light.svg', dark: './src/assets/hyperbee-dark.svg' },
      social: repository ? [{ icon: 'github', label: 'GitHub', href: `https://github.com/${repository}` }] : [],
      markdown: { processedDirs: ['../site'] },
      customCss: ['@fontsource-variable/outfit', '@fontsource-variable/jetbrains-mono', './src/styles/site.css'],
      components: {
        PageTitle: './src/components/PageTitle.astro',
        Footer: './src/components/Footer.astro',
      },
      sidebar: sidebarFromFrontMatter(content),
    }),
  ],
});
