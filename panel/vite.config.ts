import { defineConfig } from 'vite'
import { svelte } from '@sveltejs/vite-plugin-svelte'

// Сборка кладётся прямо в wwwroot агента, чтобы он раздавал панель сам.
export default defineConfig({
  plugins: [svelte()],
  build: {
    outDir: '../agent/DeckPanel.Agent/wwwroot',
    emptyOutDir: true,
  },
  server: {
    host: true,
    port: 5173,
    proxy: {
      '/ws': { target: 'ws://localhost:4780', ws: true },
      '/api': { target: 'http://localhost:4780' },
    },
  },
})
