import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// HTTP is permitted only for this synthetic loopback development shell.
// Deploy under a single trusted HTTPS origin after the security milestone.
export default defineConfig({
  plugins: [react()],
  server: {
    host: 'localhost',
    port: 5178,
    strictPort: true,
    proxy: { '/api': { target: 'http://localhost:5188' } },
  },
  preview: { host: 'localhost' },
})
