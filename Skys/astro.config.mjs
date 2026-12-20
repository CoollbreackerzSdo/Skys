import { defineConfig } from 'astro/config';
import tailwindcss from '@tailwindcss/vite';

const serviceDiscovery =
  process.env.services__forest_server__https__0 ??
  process.env.services__forest_server__http__0 ??
  process.env.services__forest__https__0 ??
  process.env.services__forest__http__0;

const apiTarget =
  process.env.SKYS_API_TARGET ??
  serviceDiscovery ??
  process.env.PUBLIC_API_URL ??
  'https://localhost:7011';

export default defineConfig({
  output: 'static',
  server: {
    port: 4321,
    host: true,
  },
  vite: {
    plugins: [tailwindcss()],
    server: {
      proxy: {
        '/api': {
          target: apiTarget,
          changeOrigin: true,
          secure: false,
          rewrite: (path) => path.replace(/^\/api/, ''),
        },
      },
    },
  },
});
