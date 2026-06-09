
export default {
  bootstrap: () => import('./main.server.mjs').then(m => m.default),
  inlineCriticalCss: true,
  baseHref: '/',
  locale: undefined,
  routes: undefined,
  entryPointToBrowserMapping: {},
  assets: {
    'index.csr.html': {size: 4522, hash: '6b7d8e39dae6b6ffdf6f4d4073387100d147fe1bde7fcac6dad193dc93ba5449', text: () => import('./assets-chunks/index_csr_html.mjs').then(m => m.default)},
    'index.server.html': {size: 2740, hash: '4c669eb43ae9585b2d0f52120c89e7949604765b37b3ad868456a0208ab32d1b', text: () => import('./assets-chunks/index_server_html.mjs').then(m => m.default)},
    'styles-LJ526LWE.css': {size: 355664, hash: 'mXTUu65jZAs', text: () => import('./assets-chunks/styles-LJ526LWE_css.mjs').then(m => m.default)}
  },
};
