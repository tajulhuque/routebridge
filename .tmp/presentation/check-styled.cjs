const { chromium } = require('../../tests/RouteBridge.E2E/node_modules/playwright');
const fs = require('node:fs');
const path = require('node:path');
(async () => {
  const browser = await chromium.launch({ channel: 'msedge', headless: true });
  const page = await browser.newPage({ viewport: { width: 1440, height: 900 } });
  const errors = [];
  page.on('pageerror', e => errors.push(e.message));
  await page.goto('file:///' + path.resolve('docs/presentation/routebridge-introduction-styled.html').replaceAll('\\', '/'));
  await page.emulateMedia({ reducedMotion: 'reduce' });
  const count = await page.locator('.slide').count();
  const layoutProblems = [];
  for (let i = 0; i < count; i++) {
    await page.locator('.dot').nth(i).click();
    const initial = await page.locator('.slide:not([hidden]) .reveal[data-visible="true"]').count();
    if (initial !== 0) throw Error('Slide must start with unrevealed points');
    const total = Number((await page.locator('#build-counter').textContent()).split('/')[1].trim());
    for (let step = 1; step <= total; step++) {
      await page.keyboard.press('ArrowRight');
      if (await page.locator('#counter').textContent() !== `${i + 1} / ${count}`) throw Error('Advanced slide before finishing reveals');
      if (await page.locator('#build-counter').textContent() !== `Point ${step} / ${total}`) throw Error('Reveal sequencing failed');
    }
    await page.keyboard.press('ArrowLeft');
    if (await page.locator('#build-counter').textContent() !== `Point ${total - 1} / ${total}`) throw Error('Reverse reveal failed');
    await page.locator('#show-all').click();
    const result = await page.evaluate(() => {
      const slide = document.querySelector('.slide:not([hidden])');
      const bounds = slide.getBoundingClientRect();
      const footer = slide.querySelector('.footer').getBoundingClientRect();
      const problems = [...slide.querySelectorAll('h1,h2,h3,p,.check,.amount,.spec-row,.question,.source-links')].filter(el => {
        const r = el.getBoundingClientRect();
        return r.right > bounds.right + 1 || r.left < bounds.left - 1 || r.bottom > footer.top - 2;
      }).map(el => ({text:el.textContent,bottom:el.getBoundingClientRect().bottom,footer:footer.top}));
      return { label: slide.getAttribute('aria-label'), problems };
    });
    console.log(JSON.stringify(result));
    await page.screenshot({ path: `.tmp/presentation/styled-${i + 1}.png` });
    if (result.problems.length) layoutProblems.push(result);
  }
  await page.keyboard.press('Home');
  await page.screenshot({ path: '.tmp/presentation/reveal-title-only.png' });
  await page.keyboard.press('ArrowRight');
  await page.screenshot({ path: '.tmp/presentation/reveal-first-point.png' });
  if (await page.locator('#counter').textContent() !== `1 / ${count}`) throw Error('Reveal should stay on the slide');
  await page.keyboard.press('a');
  await page.keyboard.press('ArrowRight');
  if (await page.locator('#counter').textContent() !== `2 / ${count}`) throw Error('Finished reveals should advance');
  await page.keyboard.press('ArrowLeft');
  if (await page.locator('#counter').textContent() !== `1 / ${count}`) throw Error('Back should return to previous slide');
  if (await page.locator('#build-counter').textContent() !== 'Point 4 / 4') throw Error('Previous slide should retain its revealed points');
  await page.keyboard.press('n');
  if (!await page.locator('#notes').isVisible()) throw Error('Notes failed');
  await page.keyboard.press('Escape');
  await page.keyboard.press('End');
  if (!await page.locator('#next').isDisabled()) throw Error('End boundary failed');
  for (const size of [{ width: 1280, height: 720 }, { width: 390, height: 844 }]) {
    await page.setViewportSize(size);
    await page.waitForFunction(() => { const r = document.querySelector('.slide:not([hidden])').getBoundingClientRect(); return r.left >= -1 && r.right <= innerWidth + 1 && r.top >= -1 && r.bottom <= innerHeight - 67; });
    if (await page.evaluate(() => document.documentElement.scrollWidth > innerWidth)) throw Error('Controls overflow screen');
  }
  if (errors.length) throw Error(errors.join('\n'));
  if (layoutProblems.length) throw Error('Slide overflow: '+JSON.stringify(layoutProblems));
  console.log(`PASS: ${count} layouts; forward and reverse reveals on every slide; show-all; slide boundaries; notes; desktop/mobile fitting; zero browser errors.`);
  await browser.close();
})().catch(error => { console.error(error); process.exit(1); });
