import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// portata 5173 e dozvolena vo CORS na backend-ot
export default defineConfig({ plugins: [react()], server: { port: 5173, strictPort: true } })
