import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// Aspire injects the API URL via environment variables at runtime
const apiUrl = process.env['services__bamwatchtower-api__http__0']
  || process.env.BAMWATCHTOWER_API_HTTP
  || 'http://localhost:5194'

const port = parseInt(process.env.PORT || '5173')

export default defineConfig({
  plugins: [react()],
  server: {
    port,
    strictPort: true,
    // Allow HMR to work when accessed via Aspire proxy on a different port
    hmr: { clientPort: port },
    host: '0.0.0.0',
    proxy: {
      '/api': {
        target: apiUrl,
        changeOrigin: true,
      }
    }
  }
})
