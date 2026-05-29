import react from '@vitejs/plugin-react-swc';
import { componentTagger } from 'lovable-tagger';
import path from 'path';
import { visualizer } from 'rollup-plugin-visualizer';
import { defineConfig } from 'vite';
import { imagetools } from 'vite-imagetools';

// https://vitejs.dev/config/
export default defineConfig(({ mode }) => ({
  server: {
    host: '::',
    port: 8080,
  },
  plugins: [
    react(),
    mode === 'development' && componentTagger(),
    // PERF-014: Image optimization - converts to WebP, optimizes quality
    imagetools({
      defaultDirectives: (url) => {
        return new URLSearchParams({
          format: 'webp', // Convert to WebP for better compression
          quality: '80', // 80% quality - good balance
        });
      },
    }),
    // PERF-011: Bundle analysis - only in analyze mode
    process.env.ANALYZE === 'true' &&
      visualizer({
        filename: './dist/stats.html',
        open: true,
        gzipSize: true,
        brotliSize: true,
        template: 'treemap', // sunburst, treemap, network
      }),
  ].filter(Boolean),
  resolve: {
    alias: {
      '@': path.resolve(__dirname, './src'),
      '@features': path.resolve(__dirname, './src/features'),
      '@shared': path.resolve(__dirname, './src/features/shared'),
      '@core': path.resolve(__dirname, './src/core'),
    },
  },
  build: {
    // Warn if chunk exceeds 500KB
    chunkSizeWarningLimit: 500,

    // SECURITY: Disable source maps in production to prevent source code exposure
    // Enable only in development or when explicitly analyzing bundle
    sourcemap: mode === 'development' || process.env.ANALYZE === 'true',

    // PERF-014: Inline small assets as base64 (< 4KB)
    assetsInlineLimit: 4096,

    rollupOptions: {
      onwarn(warning, warn) {
        // Ignore PURE annotation warnings from SignalR
        if (
          warning.code === 'INVALID_ANNOTATION' &&
          warning.message.includes('@microsoft/signalr')
        ) {
          return;
        }
        warn(warning);
      },
      output: {
        // PERF-014: Organize assets by type in separate folders
        assetFileNames: (assetInfo) => {
          let extType = assetInfo.name?.split('.').at(-1) || '';

          // Images
          if (/png|jpe?g|svg|gif|tiff|bmp|ico|webp/i.test(extType)) {
            extType = 'images';
          }
          // Fonts
          else if (/woff2?|ttf|otf|eot/i.test(extType)) {
            extType = 'fonts';
          }
          // CSS and other assets stay in default assets/
          else {
            return 'assets/[name]-[hash][extname]';
          }

          return `assets/${extType}/[name]-[hash][extname]`;
        },

        // Manual chunk splitting for better caching (PERF-012, PERF-015)
        manualChunks(id) {
          // Separate node_modules into vendor chunks
          if (id.includes('node_modules')) {
            // React core (largest dependency)
            if (id.includes('react') || id.includes('react-dom')) {
              return 'react-vendor';
            }
            // React Router (separate for better caching)
            if (id.includes('react-router')) {
              return 'router-vendor';
            }
            // Radix UI components (large UI library)
            if (id.includes('@radix-ui')) {
              return 'ui-vendor';
            }
            // TanStack Query
            if (id.includes('@tanstack')) {
              return 'query-vendor';
            }
            // Lucide icons (already optimized via barrel exports)
            if (id.includes('lucide-react')) {
              return 'icons-vendor';
            }
            // Recharts (heavy charting library - admin only)
            if (id.includes('recharts') || id.includes('d3-')) {
              return 'charts-vendor';
            }
            // Plotly (VERY heavy - 3-4MB - admin only, rarely used)
            if (id.includes('plotly')) {
              return 'plotly-vendor';
            }
            // SignalR (WebSocket library - admin/real-time only)
            if (id.includes('@microsoft/signalr')) {
              return 'signalr-vendor';
            }
            // Date utilities
            if (id.includes('date-fns')) {
              return 'date-vendor';
            }
            // Form libraries
            if (id.includes('react-hook-form') || id.includes('zod')) {
              return 'forms-vendor';
            }
            // DnD Kit (drag and drop - admin only)
            if (id.includes('@dnd-kit')) {
              return 'dnd-vendor';
            }
            // Embla Carousel
            if (id.includes('embla-carousel')) {
              return 'carousel-vendor';
            }
            // React Table (admin only)
            if (id.includes('@tanstack/react-table')) {
              return 'table-vendor';
            }
            // Other smaller dependencies
            return 'vendor';
          }

          // Feature-based code splitting for better caching
          // Admin bundle - only loaded for admin users
          if (id.includes('/features/admin/')) {
            return 'admin';
          }

          // Moderation bundle - less frequently used
          if (id.includes('/features/moderation/')) {
            return 'moderation';
          }
        },
      },
    },
  },
}));
