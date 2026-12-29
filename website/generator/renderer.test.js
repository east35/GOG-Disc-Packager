import { test } from 'node:test';
import assert from 'node:assert/strict';
import { createRenderer } from './template.js';
import { newProject } from './model.js';

// Track the linear part of the canvas transform to measure rendered image
// proportions. Translation does not affect an image's width or height.
function canvasDocument(logo, draws) {
  return { createElement() {
    let matrix = [1, 0, 0, 1];
    const stack = [];
    const ctx = new Proxy({
      getTransform() {
        const [a, b, c, d] = matrix;
        return { a, b, c, d };
      },
      scale(x, y) {
        matrix = [matrix[0] * x, matrix[1] * x, matrix[2] * y, matrix[3] * y];
      },
      rotate(angle) {
        const [a, b, c, d] = matrix, cos = Math.cos(angle), sin = Math.sin(angle);
        matrix = [a*cos+c*sin, b*cos+d*sin, -a*sin+c*cos, -b*sin+d*cos];
      },
      save() { stack.push([...matrix]); },
      restore() { matrix = stack.pop(); },
      measureText(text) { return { width: String(text).length * 3 }; },
      createLinearGradient() { return { addColorStop() {} }; },
      drawImage(image, x, y, width, height) {
        if (image === logo) draws.push({
          width: width * Math.hypot(matrix[0], matrix[1]),
          height: height * Math.hypot(matrix[2], matrix[3]),
          flipped: matrix[0] * matrix[3] - matrix[1] * matrix[2] < 0,
        });
      },
    }, { get(target, key) { return key in target ? target[key] : () => {}; } });
    return { getContext: () => ctx, setAttribute() {} };
  } };
}

test('logos keep their proportions on front, rotated spine, and disc in previews and exports', () => {
  const originalDocument = globalThis.document;
  try {
    for (const format of ['blu-ray', 'dvd']) for (const spine of ['14mm', '17mm']) {
      const logo = { width: 400, height: 100 }, draws = [];
      globalThis.document = canvasDocument(logo, draws);
      const project = newProject();
      project.case.format = format;
      project.case.spine = spine;
      const renderer = createRenderer({});
      for (const mode of ['preview', 'export']) {
        draws.length = 0;
        if (mode === 'preview') renderer.render(project, { spineLogo: logo });
        else for (const page of renderer.exportPages(project, { spineLogo: logo })) assert.ok(page.canvas);
        assert.equal(draws.length, 3, `${format}/${spine}/${mode}: front, spine, disc`);
        for (const [index, draw] of draws.entries()) {
          assert.ok(Math.abs(draw.width / draw.height - 4) < 1e-10,
            `${format}/${spine}/${mode} logo ${index} has ratio ${draw.width / draw.height}`);
        }
      }
    }
  } finally {
    if (originalDocument === undefined) delete globalThis.document;
    else globalThis.document = originalDocument;
  }
});

test('upside-down CD logo assets are flipped upright on the case and disc', () => {
  const originalDocument = globalThis.document;
  try {
    for (const type of ['cd', 'dvd', 'blu-ray']) for (const color of ['black', 'white']) {
      const mark = { width: 400, height: 200 }, draws = [];
      globalThis.document = canvasDocument(mark, draws);
      const project = newProject();
      project.media.type = type;
      project.game.artwork.mediaMarkColor = color;
      createRenderer({ [type]: mark, [`${type}-${color}`]: mark }).render(project, {});
      assert.deepEqual(draws.map(draw => draw.flipped), [type === 'cd', type === 'cd'], `${type}/${color}`);
    }
  } finally {
    if (originalDocument === undefined) delete globalThis.document;
    else globalThis.document = originalDocument;
  }
});
