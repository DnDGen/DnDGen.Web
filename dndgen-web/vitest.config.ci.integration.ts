import { defineConfig } from 'vitest/config';
import angular from '@analogjs/vite-plugin-angular';

export default defineConfig({
  plugins: [angular()],
  test: {
    globals: false,
    environment: 'jsdom',
    watch: false,
    // Set by scripts/test-with-local-apis.mjs; otherwise the tests call the live APIs.
    setupFiles: process.env["LOCAL_APIS"] ? ["./vitest.setup.local-apis.ts"] : [],
    testTimeout: 60000,
    hookTimeout: 60000,
    pool: 'forks',
    retry: {
      count: 2,
      delay: 5000,
    },

    coverage: {
      provider: 'v8',
      reporter: ['text', 'json', 'html'],
      exclude: ['**/*.spec.ts', '**/*.config.ts']
    },

    reporters: ['default', 'junit'],

    server: {
      deps: {
        inline: ['@angular/**', '@ng-bootstrap/**']
      }
    }
  },
  resolve: {
    alias: {
      '@': '/src'
    }
  }
});
