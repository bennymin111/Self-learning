import { defineConfig } from 'vite';

export default defineConfig({
  root: '.',
  build: {
    outDir: '../wwwroot',
    emptyOutDir: true,
  },
  server: {
    port: 5174,
    proxy: {
      // Forward all /api calls to the .NET backend during dev
      '/api': {
        target: 'http://localhost:5033',
        changeOrigin: true,
      },
    },
  },
});
