/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{vue,js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      colors: {
        win: {
          blue: '#0078D7',
          hover: '#E8E8E8',
          text: '#1F1F1F',
          textSec: '#5E5E5E',
          border: '#E5E5E5',
          today: '#0078D7',
          weekend: '#FF4D4F',
          work: '#F0F0F0',
          holiday: '#FDE9E9',
        }
      },
      fontFamily: {
        sans: ['"Segoe UI"', '"Microsoft YaHei"', 'sans-serif'],
      }
    },
  },
  plugins: [],
}
