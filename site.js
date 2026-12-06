// Hero switch: the same screen in another view or brand colour.
const screen = document.getElementById('screen');
const views = [...document.querySelectorAll('[data-view]')];
const tones = [...document.querySelectorAll('[data-tone]')];
const descriptions = {
  'my-work': 'Servora agent workspace with open incidents, priorities and recent activity',
  portal: 'Servora employee portal with search, service categories and popular services',
};
const pressed = buttons => buttons.find(b => b.getAttribute('aria-pressed') === 'true');
const address = (view, tone) => `img/${view.dataset.view}-${tone.dataset.tone}.webp`;

function select(buttons, button) {
  buttons.forEach(b => b.setAttribute('aria-pressed', String(b === button)));
  const view = pressed(views);
  const tone = pressed(tones);
  document.documentElement.style.setProperty('--brand', tone.dataset.color);
  screen.src = address(view, tone);
  screen.alt = descriptions[view.dataset.view];
}

for (const buttons of [views, tones]) {
  for (const button of buttons) {
    button.addEventListener('click', () => select(buttons, button));
    button.addEventListener('pointerenter', () => {
      new Image().src = buttons === views ? address(button, pressed(tones)) : address(pressed(views), button);
    });
  }
}
tones.forEach(b => b.style.setProperty('--swatch', b.dataset.color));

// Point the download links at the newest installer. Without the API they lead to the release page.
fetch('https://api.github.com/repos/flattifabi/Servora/releases?per_page=5')
  .then(response => (response.ok ? response.json() : []))
  .then(releases => {
    for (const release of releases) {
      const installer = release.assets.find(a => /^ServoraSetup-.*\.exe$/.test(a.name));
      if (installer && !release.draft) {
        document.querySelectorAll('[data-download]').forEach(link => { link.href = installer.browser_download_url; });
        const size = Math.round(installer.size / 1048576);
        document.querySelector('[data-release]').textContent =
          `Version ${release.tag_name.replace(/^v/, '')}, ${size} MB. Free and open source under the MIT licence.`;
        return;
      }
    }
  })
  .catch(() => { /* keep the release page links */ });
