import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

const local = {
  host: 'localhost',
  port: 5173,
  strictPort: true,
  proxy: { '/api': { target: 'http://127.0.0.1:5264', changeOrigin: true } },
}
export default defineConfig({
  base: './',
  plugins: [react(), tailwindcss()],
  server: local,
  preview: local,
})
