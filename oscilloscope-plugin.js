/**
 * Oscilloscope Pro - Universal HTML5 Embeddable Plugin
 * Works on any computer and any modern browser (Windows, macOS, Linux) with zero dependencies.
 *
 * Usage:
 *   <div id="my-scope" style="width:100%;height:680px;"></div>
 *   <script src="oscilloscope-plugin.js"></script>
 *   <script>OscilloscopeProPlugin.mount('#my-scope', { src: './index.html' });</script>
 *
 * Or declarative:
 *   <div data-oscilloscope-plugin data-height="680px"></div>
 */
(function (global) {
  'use strict';

  function mount(target, options) {
    var el = typeof target === 'string' ? document.querySelector(target) : target;
    if (!el) throw new Error('OscilloscopeProPlugin: target element not found');
    var opts = options || {};
    var src = opts.src || el.getAttribute('data-src') || './index.html';
    var height = opts.height || el.getAttribute('data-height') || '680px';

    var iframe = document.createElement('iframe');
    iframe.src = src;
    iframe.title = 'Oscilloscope Pro 4-Ch Digital Storage Oscilloscope';
    iframe.style.width = '100%';
    iframe.style.height = height;
    iframe.style.border = '1px solid #23334e';
    iframe.style.borderRadius = '8px';
    iframe.style.background = '#080c14';
    iframe.setAttribute('allow', 'microphone');

    el.innerHTML = '';
    el.appendChild(iframe);
    return {
      iframe: iframe,
      destroy: function () { el.innerHTML = ''; }
    };
  }

  function autoMount() {
    var nodes = document.querySelectorAll('[data-oscilloscope-plugin]');
    for (var i = 0; i < nodes.length; i++) {
      mount(nodes[i]);
    }
  }

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', autoMount);
  } else {
    autoMount();
  }

  global.OscilloscopeProPlugin = {
    version: '1.0.0',
    mount: mount,
    autoMount: autoMount
  };
})(window);
