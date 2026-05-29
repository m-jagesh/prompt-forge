#!/usr/bin/env node
/**
 * PERF-013: Replace lucide-react imports with @shared/icons
 * 
 * This script automatically updates all icon imports to use the centralized
 * barrel export for better tree-shaking and ~200 KB bundle size reduction.
 * 
 * Usage:
 *   node scripts/fix-icon-imports.js
 * 
 * What it does:
 * 1. Finds all .tsx and .ts files
 * 2. Replaces: import { Icon } from 'lucide-react'
 *    With: import { Icon } from '@shared/icons'
 * 3. Reports changes made
 */

const fs = require('fs');
const path = require('path');
const { promisify } = require('util');

const readFile = promisify(fs.readFile);
const writeFile = promisify(fs.writeFile);
const readdir = promisify(fs.readdir);
const stat = promisify(fs.stat);

// ANSI colors for console output
const colors = {
  reset: '\x1b[0m',
  bright: '\x1b[1m',
  green: '\x1b[32m',
  yellow: '\x1b[33m',
  blue: '\x1b[34m',
  cyan: '\x1b[36m',
};

let filesChanged = 0;
let totalReplacements = 0;

/**
 * Recursively find all TypeScript/TSX files
 */
async function findFiles(dir, fileList = []) {
  const files = await readdir(dir);
  
  for (const file of files) {
    const filePath = path.join(dir, file);
    const fileStat = await stat(filePath);
    
    if (fileStat.isDirectory()) {
      // Skip node_modules, dist, build directories
      if (!['node_modules', 'dist', 'build', '.git'].includes(file)) {
        await findFiles(filePath, fileList);
      }
    } else if (file.endsWith('.tsx') || file.endsWith('.ts')) {
      // Skip generated files and test files
      if (!file.includes('.generated.') && !file.includes('.test.')) {
        fileList.push(filePath);
      }
    }
  }
  
  return fileList;
}

/**
 * Replace lucide-react imports in a file
 */
async function processFile(filePath) {
  const content = await readFile(filePath, 'utf8');
  
  // Match: import { IconNames } from 'lucide-react';
  // or: import { IconNames } from "lucide-react";
  const regex = /import\s*\{([^}]+)\}\s*from\s*['"]lucide-react['"];?/g;
  
  let matches = 0;
  const newContent = content.replace(regex, (match, icons) => {
    matches++;
    return `import {${icons}} from '@shared/icons';`;
  });
  
  if (matches > 0) {
    await writeFile(filePath, newContent, 'utf8');
    filesChanged++;
    totalReplacements += matches;
    
    const relativePath = path.relative(process.cwd(), filePath);
    console.log(
      `${colors.green}✓${colors.reset} ${relativePath} ${colors.cyan}(${matches} ${matches === 1 ? 'import' : 'imports'})${colors.reset}`
    );
  }
  
  return matches;
}

/**
 * Main execution
 */
async function main() {
  console.log(`${colors.bright}${colors.blue}`);
  console.log('=================================================');
  console.log('  PERF-013: Fix Icon Imports for Tree-Shaking');
  console.log('=================================================');
  console.log(colors.reset);
  console.log('Replacing lucide-react imports with @shared/icons...\n');
  
  try {
    const srcDir = path.join(__dirname, '..', 'src');
    const files = await findFiles(srcDir);
    
    console.log(`${colors.cyan}Found ${files.length} TypeScript files${colors.reset}\n`);
    
    for (const file of files) {
      await processFile(file);
    }
    
    console.log();
    console.log(`${colors.bright}${colors.green}✓ Complete!${colors.reset}`);
    console.log(`${colors.cyan}Files changed: ${filesChanged}${colors.reset}`);
    console.log(`${colors.cyan}Total replacements: ${totalReplacements}${colors.reset}`);
    
    if (filesChanged > 0) {
      console.log();
      console.log(`${colors.yellow}Next steps:${colors.reset}`);
      console.log('1. Run: npm run analyze');
      console.log('2. Verify bundle size reduced by ~200 KB');
      console.log('3. Test the app: npm run dev');
      console.log('4. Run tests: npm test');
    } else {
      console.log();
      console.log(`${colors.yellow}No files needed updating!${colors.reset}`);
    }
    
  } catch (error) {
    console.error(`${colors.bright}${colors.red}Error:${colors.reset}`, error.message);
    process.exit(1);
  }
}

// Run the script
main();
