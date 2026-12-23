/* Project Lantern: which drawings the game needs as pictures, apart from the Lantern Spirits. tools/build-sheets.mjs
   makes one picture of each sheet. Every part is drawn round its own 0,0, which is where Unity holds and turns it.
   scale: pixels for one unit of the drawing, so 2 is 200 pixels for one unit in Unity. */
(function (root) {
  'use strict';
  const need = (name, file) => root[name] || (typeof require !== 'undefined' ? require(file) : null);
  const W = need('WorldArt', './world-art.js');

  const part = (name, box, art) => ({ name, box, art });

  root.LanternSheets = {
    // Signs over the players' heads.
    signs: () => ({ scale: 2, width: 256, parts: [part('own-marker', [-26, -40, 52, 46], W.marker(0, 0))] })
  };
  if (typeof module !== 'undefined' && module.exports) module.exports = root.LanternSheets;
})(typeof window !== 'undefined' ? window : globalThis);
