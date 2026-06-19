/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{js,jsx,ts,tsx}'],
  darkMode: 'class',
  theme: {
    extend: {
      colors: {
        cyber: {
          bg:       'var(--color-bg)',
          surface:  'var(--color-surface)',
          card:     'var(--color-card)',
          border:   'var(--color-border)',
          'border-light': 'var(--color-border-light)',
          cyan:     'var(--cyan)',
          purple:   'var(--purple)',
          amber:    'var(--amber)',
          green:    'var(--green)',
          red:      'var(--red)',
          text:     'var(--color-text)',
          muted:    '#64748b',
        },
      },
      fontFamily: {
        mono: ['"JetBrains Mono"', '"Fira Code"', 'ui-monospace', 'monospace'],
        sans: ['"Inter"', 'ui-sans-serif', 'system-ui'],
      },
      boxShadow: {
        'glow-cyan':   '0 0 10px rgba(0, 212, 255, 0.15)',
        'glow-purple': '0 0 10px rgba(124, 58, 237, 0.15)',
        'glow-amber':  '0 0 10px rgba(245, 158, 11, 0.15)',
        'glow-green':  '0 0 10px rgba(16, 185, 129, 0.15)',
      },
      backgroundImage: {
        'grid-pattern': `linear-gradient(var(--grid-line) 1px, transparent 1px),
                         linear-gradient(90deg, var(--grid-line) 1px, transparent 1px)`,
      },
      backgroundSize: {
        'grid': '40px 40px',
      },
      animation: {
        'pulse-slow': 'pulse 3s cubic-bezier(0.4, 0, 0.6, 1) infinite',
        'scan':       'scan 3s linear infinite',
      },
      keyframes: {
        scan: {
          '0%':   { transform: 'translateY(-100%)' },
          '100%': { transform: 'translateY(100vh)' },
        },
      },
    },
  },
  plugins: [],
}

