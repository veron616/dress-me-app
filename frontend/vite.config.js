import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': {
        target: 'http://26.75.210.184:5123',
        changeOrigin: true,
        secure: false,
      },
    },
  },
});