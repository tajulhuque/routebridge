const slides = [...document.querySelectorAll('.slide')];
const deck = document.querySelector('.deck'), viewport = document.querySelector('.viewport');
const sequence = [
  ['.intro-layout .lead', '.intro-side > div:nth-child(1)', '.intro-side > div:nth-child(2)', '.intro-side > div:nth-child(3)'],
  ['.column:nth-child(1)', '.column:nth-child(2)', '.column:nth-child(3)', '.takeaway'],
  ['.domain-party:nth-child(1)', '.domain-chain > :nth-child(2), .domain-party:nth-child(3)', '.domain-chain > :nth-child(4), .domain-party:nth-child(5)', '.broker-line'],
  ['.wide-lead', '.column:nth-child(1)', '.column:nth-child(2)', '.column:nth-child(3)', '.takeaway'],
  ['.step:nth-child(1)', '.step:nth-child(2)', '.step:nth-child(3)', '.step:nth-child(4)', '.takeaway'],
  ['.step:nth-child(1)', '.step:nth-child(2)', '.step:nth-child(3)', '.step:nth-child(4)'],
  ['.exception-trigger', '.exception-action:nth-child(1)', '.exception-action:nth-child(2)', '.exception-action:nth-child(3)'],
  ['.policy-section:nth-child(1)', '.policy-section:nth-child(2)', '.shared-rule'],
  ['.demo-row:nth-child(1)', '.demo-row:nth-child(2)', '.demo-row:nth-child(3)', '.demo-row:nth-child(4)', '.demo-observe'],
  ['.wide-lead', '.end-questions > p:nth-child(1)', '.end-questions > p:nth-child(2)', '.end-questions > p:nth-child(3)', '.takeaway']
];
const groups = slides.map((slide, index) => (sequence[index] || []).map(selector => [...slide.querySelectorAll(selector)]).filter(group => group.length));
groups.flat(2).forEach(element => element.classList.add('reveal'));
const progress = slides.map(() => 0);
let current = 0;
const previous = document.getElementById('previous'), next = document.getElementById('next');
const notesPanel = document.getElementById('notes'), notesButton = document.getElementById('notes-button');
const dots = slides.map((slide, index) => {
  const button = document.createElement('button'); button.className = 'dot';
  button.setAttribute('aria-label', `Go to slide ${index + 1}`);
  button.onclick = () => { progress[index] = 0; show(index); };
  document.getElementById('dots').append(button); return button;
});
function resize() {
  const style = getComputedStyle(viewport);
  const scale = Math.max(.1, Math.min((viewport.clientWidth - parseFloat(style.paddingLeft) - parseFloat(style.paddingRight)) / 1280, (viewport.clientHeight - parseFloat(style.paddingTop) - parseFloat(style.paddingBottom)) / 720));
  deck.style.transform = `scale(${scale})`;
}
function show(index) {
  current = Math.max(0, Math.min(slides.length - 1, index));
  slides.forEach((slide, i) => {
    slide.hidden = i !== current;
    groups[i].forEach((group, step) => group.forEach(element => {
      const visible = step < progress[i];
      element.dataset.visible = String(visible);
      element.setAttribute('aria-hidden', String(!visible));
      element.inert = !visible;
    }));
  });
  dots.forEach((dot, i) => dot.setAttribute('aria-current', String(i === current)));
  previous.disabled = current === 0 && progress[current] === 0;
  next.disabled = current === slides.length - 1 && progress[current] === groups[current].length;
  document.getElementById('counter').textContent = `${current + 1} / ${slides.length}`;
  document.getElementById('build-counter').textContent = groups[current].length ? `Point ${progress[current]} / ${groups[current].length}` : '';
  next.setAttribute('aria-label', progress[current] < groups[current].length ? 'Reveal next point' : 'Next slide');
  document.getElementById('note-text').textContent = notes[current];
}
function advance() {
  if (progress[current] < groups[current].length) { progress[current]++; show(current); }
  else if (current < slides.length - 1) { progress[current + 1] = 0; show(current + 1); }
}
function retreat() {
  if (progress[current] > 0) { progress[current]--; show(current); }
  else if (current > 0) { progress[current - 1] = groups[current - 1].length; show(current - 1); }
}
function toggleNotes() { notesPanel.hidden = !notesPanel.hidden; notesButton.setAttribute('aria-expanded', String(!notesPanel.hidden)); }
async function toggleFullscreen() {
  try { if (document.fullscreenElement) await document.exitFullscreen(); else await document.documentElement.requestFullscreen(); }
  catch { document.getElementById('fullscreen').textContent = 'Use F11'; }
}
previous.onclick = retreat; next.onclick = advance;
notesButton.onclick = toggleNotes; document.getElementById('fullscreen').onclick = toggleFullscreen;
document.getElementById('show-all').onclick = () => { progress[current] = groups[current].length; show(current); };
document.addEventListener('keydown', event => {
  if (event.altKey || event.ctrlKey || event.metaKey) return;
  if (event.target.closest('button,a') && (event.key === ' ' || event.key === 'Enter')) return;
  if (['ArrowRight', 'PageDown', ' '].includes(event.key)) { event.preventDefault(); advance(); }
  else if (['ArrowLeft', 'PageUp'].includes(event.key)) { event.preventDefault(); retreat(); }
  else if (event.key === 'Home') { event.preventDefault(); progress[0] = 0; show(0); }
  else if (event.key === 'End') { event.preventDefault(); progress[slides.length - 1] = groups[slides.length - 1].length; show(slides.length - 1); }
  else if (event.key.toLowerCase() === 'a') { progress[current] = groups[current].length; show(current); }
  else if (event.key.toLowerCase() === 'f') toggleFullscreen();
  else if (event.key.toLowerCase() === 'n') toggleNotes();
  else if (event.key === 'Escape' && !notesPanel.hidden) toggleNotes();
});
window.addEventListener('resize', resize); document.addEventListener('fullscreenchange', resize);
show(0); resize();
