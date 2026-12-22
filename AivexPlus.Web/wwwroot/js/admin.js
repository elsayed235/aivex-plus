{
const $ = (q, r = document) => r.querySelector(q), $$ = (q, r = document) => [...r.querySelectorAll(q)];
const UI = JSON.parse($('#ui').textContent), root = document.documentElement;

/* toast, theme, menu, confirmations */
const toast = $('#toast'); let toastTimer;
const say = (text, bad) => {
  toast.textContent = text; toast.classList.toggle('bad', !!bad); toast.classList.add('on');
  clearTimeout(toastTimer); toastTimer = setTimeout(() => toast.classList.remove('on'), bad ? 8000 : 3500);
};
if (toast.textContent.trim()) say(toast.textContent.trim(), toast.classList.contains('bad'));
$('#mode').onclick = () => {
  root.dataset.mode = root.dataset.mode === 'dark' ? 'light' : 'dark';
  try { localStorage.setItem('aivex-admin-mode', root.dataset.mode); } catch {}
};
const side = $('#side'), menu = $('#menu');
const toggleMenu = open => { side.classList.toggle('open', open); menu.ariaExpanded = String(open); };
menu.onclick = e => { e.stopPropagation(); toggleMenu(!side.classList.contains('open')); };
document.addEventListener('click', e => { if (!side.contains(e.target)) toggleMenu(false); });
document.addEventListener('keydown', e => { if (e.key === 'Escape') toggleMenu(false); });
document.addEventListener('submit', e => { const q = e.target.dataset.confirm; if (q && !confirm(q)) e.preventDefault(); });
$$('time').forEach(t => { // stored in UTC, shown in the reader's own time
  const d = new Date(t.dateTime); if (!isNaN(d)) t.textContent = d.toLocaleString(root.lang === 'ar' ? 'ar-EG-u-nu-latn' : 'en-GB', { dateStyle: 'medium', timeStyle: 'short' });
});
const post = async (url, data) => {
  const body = data instanceof FormData ? data : new URLSearchParams(data);
  const r = await fetch(url, { method: 'POST', body, headers: { RequestVerificationToken: UI.token } }).catch(() => null);
  if (r?.ok) return r;
  const error = await r?.json().catch(() => null);
  throw Error(error?.error || UI.failed);
};

/* unsaved changes */
let dirty = false;
const form = $('[data-dirty]');
const touch = () => { dirty = true; $('#dirty').textContent = UI.unsaved; };
if (form) {
  form.addEventListener('input', touch);
  form.addEventListener('submit', () => dirty = false);
  addEventListener('beforeunload', e => { if (dirty) e.preventDefault(); });
}

/* live preview: the frame shows the real page, edits are painted onto it before saving */
const prev = $('#prev');
const site = () => prev && $('iframe', prev).contentDocument;
if (prev) {
  const frame = $('iframe', prev), box = $('.frame', prev);
  const value = seg => $(`[data-seg=${seg}] [aria-pressed=true]`, prev).value;
  const fit = () => {
    const w = +value('width'), k = Math.min(1, box.clientWidth / w);
    frame.style.width = w + 'px'; frame.style.height = box.clientHeight / k + 'px';
    frame.style.transform = `translateX(${(box.clientWidth - w * k) / 2}px) scale(${k})`;
  };
  const show = () => { // scrollIntoView would scroll the dashboard too
    const at = site()?.getElementById(prev.dataset.anchor), w = frame.contentWindow;
    if (at) w.scrollTo(0, at.id === 'top' ? 0 : at.getBoundingClientRect().top + w.scrollY - 70);
  };
  const ready = () => {
    const api = frame.contentWindow.aivexPreview; if (!api) return;
    api.lang(value('lang')); api.mode(value('mode')); $$('[data-text],[data-setting],[data-img],[data-var]').forEach(paint); fit(); requestAnimationFrame(() => requestAnimationFrame(show)); // the hero height depends on the frame size
    site().addEventListener('click', e => { if (e.target.closest('a')) e.preventDefault(); }, true);
  };
  frame.addEventListener('load', ready); if (frame.contentDocument?.readyState === 'complete') ready();
  new ResizeObserver(fit).observe(box);
  prev.onclick = e => {
    const b = e.target.closest('[data-seg] button'); if (!b) return;
    $$('button', b.parentElement).forEach(x => x.ariaPressed = String(x === b));
    const api = frame.contentWindow.aivexPreview;
    if (b.parentElement.dataset.seg === 'width') fit(); else api?.[b.parentElement.dataset.seg](b.value);
    show();
  };
}
function paint(el) {
  const doc = site(); if (!doc?.body) return;
  const d = el.dataset;
  if (d.text) {
    const get = l => $(`[name="t:${d.text}:${l}"]`).value.trim().replace('{year}', new Date().getFullYear()), en = get('en'), ar = get('ar');
    $$(`[data-k="${d.text}"]`, doc).forEach(n => { n.dataset.en = en || ar; n.dataset.ar = ar || en; n.textContent = doc.documentElement.lang === 'ar' ? n.dataset.ar : n.dataset.en; });
  } else if (d.setting) $$(`[data-s="${d.setting}"]`, doc).forEach(n => n.textContent = el.value);
  else if (d.img) $$(`img[data-s="${d.img}"]`, doc).forEach(n => { if (el.value) n.src = el.value; });
  else if (d.var) {
    const css = m => $$(`[data-mode=${m}][data-var]`).filter(x => /^#[\da-f]{6}$/i.test(x.value) && x.value.toLowerCase() !== x.dataset.default).map(x => `${x.dataset.var}:${x.value}`).join(';');
    doc.getElementById('brand').textContent = `:root{${css('light')}}:root[data-mode=dark]{${css('dark')}}`;
  }
}
if (prev) form.addEventListener('input', e => paint(e.target));

/* colours: the swatch and the code follow each other */
$$('.color').forEach(c => {
  const [pick, code] = $$('input', c);
  pick.oninput = e => { e.stopPropagation(); code.value = pick.value; code.dispatchEvent(new Event('input', { bubbles: true })); };
  code.addEventListener('input', () => { if (/^#[\da-f]{6}$/i.test(code.value)) pick.value = code.value; });
  const reset = $('[data-default-color]', c);
  if (reset) reset.onclick = () => { code.value = code.dataset.default; code.dispatchEvent(new Event('input', { bubbles: true })); };
});

/* images: big photos are resized in the browser, so uploads stay light.
   Camera photos are always redrawn: that drops hidden data such as the GPS location. */
const shrink = async file => {
  const photo = file.type === 'image/jpeg';
  if (!photo && (!/^image\/(png|webp)$/.test(file.type) || file.size < 600 * 1024)) return file;
  try {
    const bmp = await createImageBitmap(file), k = Math.min(1, 2400 / Math.max(bmp.width, bmp.height));
    const cv = Object.assign(document.createElement('canvas'), { width: Math.round(bmp.width * k), height: Math.round(bmp.height * k) });
    cv.getContext('2d').drawImage(bmp, 0, 0, cv.width, cv.height);
    const blob = await new Promise(r => cv.toBlob(r, 'image/webp', .85));
    // Browsers without WebP encoding hand back a PNG; keep the original then.
    return blob?.type === 'image/webp' && (photo || blob.size < file.size) ? new File([blob], file.name.replace(/\.\w+$/, '') + '.webp', { type: blob.type }) : file;
  } catch { return file; }
};
const upload = async file => {
  const d = new FormData(); d.append('file', await shrink(file));
  return (await post('/admin/media/upload', d)).json();
};
const dropzone = (zone, done) => {
  const input = $('input', zone), label = $('span', zone), idle = label.textContent, err = zone.nextElementSibling;
  const take = async files => {
    if (!files.length) return; err.textContent = ''; label.textContent = UI.uploading;
    try { let last; for (const f of files) last = await upload(f); done(last); } catch (e) { err.textContent = e.message; }
    label.textContent = idle; input.value = '';
  };
  input.onchange = () => take([...input.files]);
  zone.ondragover = e => { e.preventDefault(); zone.classList.add('over'); };
  zone.ondragleave = () => zone.classList.remove('over');
  zone.ondrop = e => { e.preventDefault(); zone.classList.remove('over'); take([...e.dataTransfer.files]); };
};
$$('.drop[data-reload]').forEach(z => dropzone(z, () => location.reload()));

const lib = $('#lib'); let target;
const choose = path => {
  const input = $('input[type=hidden]', target), img = $('.thumb img', target);
  input.value = path; img.hidden = !path; if (path) img.src = path; else img.removeAttribute('src');
  $('.thumb span', target).hidden = !!path; $('[data-clear]', target).hidden = !path;
  touch(); paint(input); if (lib.open) lib.close();
};
dropzone($('.drop', lib), r => choose(r.path));
$('[data-close]', lib).onclick = () => lib.close();
$$('[data-pic]').forEach(p => {
  $('[data-clear]', p).onclick = () => { target = p; choose(''); };
  $('[data-pick]', p).onclick = async () => {
    target = p; const grid = $('.lib', lib); grid.replaceChildren(); $('.error', lib).textContent = ''; lib.showModal();
    const items = await fetch('/admin/media/list').then(r => r.json()).catch(() => null);
    if (!items) return void ($('.error', lib).textContent = UI.failed);
    grid.replaceChildren(...items.map(m => {
      const b = document.createElement('button'), i = document.createElement('img');
      b.type = 'button'; b.title = b.ariaLabel = m.name; i.src = m.path; i.alt = ''; i.loading = 'lazy'; b.append(i); b.onclick = () => choose(m.path); return b;
    }));
  };
});

/* lists: order by dragging or with the arrows, show or hide with the switch */
const refresh = () => prev && $('iframe', prev).contentWindow.location.reload();
$$('[data-list]').forEach(list => {
  let drag, before;
  const order = () => $$('li', list).map(l => l.dataset.id).join();
  const save = async () => {
    const d = new FormData(); d.append('collection', list.dataset.list); $$('li', list).forEach(l => d.append('ids', l.dataset.id));
    try { await post('/admin/items/order', d); say(UI.saved); refresh(); } catch (e) { say(e.message, true); }
  };
  list.ondragstart = e => { drag = e.target.closest('li'); before = order(); drag.classList.add('drag'); e.dataTransfer.effectAllowed = 'move'; };
  list.ondragover = e => {
    if (!drag) return; e.preventDefault(); const over = e.target.closest('li'); if (!over || over === drag) return;
    const r = over.getBoundingClientRect(); over[e.clientY > r.top + r.height / 2 ? 'after' : 'before'](drag);
  };
  list.ondragend = () => { drag.classList.remove('drag'); drag = null; if (order() !== before) save(); };
  list.onclick = e => {
    const b = e.target.closest('[data-move]'); if (!b) return; const li = b.closest('li');
    if (b.dataset.move < 0) li.previousElementSibling?.before(li); else li.nextElementSibling?.after(li);
    b.focus(); save();
  };
  list.onchange = async e => {
    if (!e.target.matches('[data-visible]')) return;
    try { await post(`/admin/items/${e.target.closest('li').dataset.id}/visible`, { on: e.target.checked }); say(UI.saved); refresh(); }
    catch (x) { e.target.checked = !e.target.checked; say(x.message, true); }
  };
});
}
