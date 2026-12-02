/* ============================================================
   GAMEVERSE – UI Interaction Helpers (Data-Free Frontend)
   ============================================================ */
(function () {
  function showToast(msg, type) {
    const color = type === 'info' ? '#00D4FF' : type === 'warn' ? '#EAB308' : type === 'error' ? '#EF4444' : '#39FF14';
    const icon = type === 'error' ? 'fa-exclamation-circle' : type === 'info' ? 'fa-info-circle' : 'fa-check-circle';
    let holder = document.getElementById('gvToastHolder');
    if (!holder) {
      holder = document.createElement('div');
      holder.id = 'gvToastHolder';
      holder.style.cssText = 'position:fixed;bottom:24px;right:24px;z-index:9999;display:flex;flex-direction:column;gap:10px;';
      document.body.appendChild(holder);
    }
    const t = document.createElement('div');
    t.style.cssText = `background:rgba(13,17,23,0.96);border:1px solid ${color};box-shadow:0 8px 24px rgba(0,0,0,0.6);border-radius:10px;padding:12px 18px;font-family:var(--font-rajdhani);font-weight:700;font-size:14px;color:${color};display:flex;gap:10px;align-items:center;animation:gvSlideUp .25s ease;`;
    t.innerHTML = `<i class="fas ${icon}"></i><span>${msg}</span>`;
    holder.appendChild(t);
    setTimeout(() => { t.style.opacity = '0'; t.style.transition = 'opacity .3s'; setTimeout(() => t.remove(), 300); }, 2600);
  }

  window.gvToast = showToast;

  // File input image preview helper
  window.gvBindImagePreview = function (inputId, previewId) {
    const input = document.getElementById(inputId);
    const preview = document.getElementById(previewId);
    if (!input || !preview) return;
    input.addEventListener('change', function () {
      const file = this.files && this.files[0];
      if (!file) return;
      const reader = new FileReader();
      reader.onload = function (e) {
        preview.src = e.target.result;
        preview.style.display = 'block';
      };
      reader.readAsDataURL(file);
    });
  };

  // Generic client-side table search helper
  window.gvBindTableSearch = function (inputId, tableId) {
    const input = document.getElementById(inputId);
    const table = document.getElementById(tableId);
    if (!input || !table) return;
    input.addEventListener('input', function () {
      const q = this.value.toLowerCase().trim();
      table.querySelectorAll('tbody tr').forEach(r => {
        r.style.display = r.textContent.toLowerCase().includes(q) ? '' : 'none';
      });
    });
  };
})();
