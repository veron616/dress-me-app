/** @type {import('tailwindcss').Config} */
export default {
  content: ["./index.html", "./src/**/*.{js,ts,jsx,tsx}"],
  theme: {
    extend: {
      fontFamily: {
        sans: ['Inter', 'system-ui', '-apple-system', 'sans-serif'],
      },
      boxShadow: {
        soft: '0 10px 30px -5px rgba(30, 64, 120, 0.08)',
        card: '0 4px 20px -2px rgba(30, 64, 120, 0.06)',
      }
    },
  },
  plugins: [],
};