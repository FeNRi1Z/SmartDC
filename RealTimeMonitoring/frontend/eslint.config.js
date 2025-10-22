// eslint.config.js
import globals from 'globals';
import pluginJs from '@eslint/js';
import pluginVue from 'eslint-plugin-vue';
import configPrettier from 'eslint-config-prettier';
import vueParser from 'vue-eslint-parser';
// STEP 1: Import the prettier plugin
import pluginPrettier from 'eslint-plugin-prettier';

export default [
  // Base JS rules
  pluginJs.configs.recommended,

  // Vue 3 rules
  ...pluginVue.configs['flat/recommended'],

  // Disables style rules that conflict with Prettier
  configPrettier,

  // Your custom configuration
  {
    files: ['**/*.{js,vue}'],
    // STEP 2: Register the prettier plugin
    plugins: {
      prettier: pluginPrettier,
    },
    languageOptions: {
      globals: {
        ...globals.browser,
        ...globals.node,
      },
      parser: vueParser,
      parserOptions: {
        ecmaVersion: 'latest',
        sourceType: 'module',
      },
    },
    rules: {
      // Your custom rules here
      'vue/multi-word-component-names': 'off',
      'no-unused-vars': 'warn',
      // Now this rule will work because the plugin is registered above
      'prettier/prettier': 'warn',
    },
  },
];
