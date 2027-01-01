import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    // While developing, calls to /api go to the API gateway.
    proxy: {
      '/api': {
        target: 'https://localhost:7000',
        changeOrigin: true,
        // Node does not read the Windows certificate store, so it can't verify the local .NET certificate.
        secure: false,
      },
    },
  },
})
