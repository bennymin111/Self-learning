import { defineConfig } from 'vite';
export default defineConfig({
  test: { environment: 'node' },
  server: { port: 5173 },
});
