import { APP_BASE_HREF } from '@angular/common';
import { renderApplication } from '@angular/platform-server';
import express from 'express';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { dirname, join, resolve } from 'node:path';
import bootstrap from './src/main.server';

export function app(): express.Express {
  const server = express();
  const serverDistFolder = dirname(fileURLToPath(import.meta.url));
  const browserDistFolder = resolve(serverDistFolder, '../browser');
  const indexHtmlPath = join(serverDistFolder, 'index.server.html');
  const indexHtml = readFileSync(indexHtmlPath, 'utf8');

  server.set('view engine', 'html');
  server.set('views', browserDistFolder);
  server.get('*.*', express.static(browserDistFolder, { maxAge: '1y' }));

  server.get('*', async (req, res, next) => {
    try {
      const url = `${req.protocol}://${req.headers.host}${req.originalUrl}`;
      const html = await renderApplication(bootstrap, {
        document: indexHtml,
        url,
        platformProviders: [{ provide: APP_BASE_HREF, useValue: req.baseUrl || '/' }]
      });

      res.send(html);
    } catch (error) {
      next(error);
    }
  });

  return server;
}

function run(): void {
  const port = process.env['PORT'] || 4000;
  app().listen(port, () => {
    console.log(`TRINETRA SSR server listening on http://localhost:${port}`);
  });
}

run();

