// Simple site JS used by homepage: add-to-cart toast and smooth scroll for anchors.

document.addEventListener('DOMContentLoaded', function () {
  // Add-to-cart handler (client-side feedback).
  document.querySelectorAll('.btn-add').forEach(btn => {
    btn.addEventListener('click', async function (e) {
      const id = this.dataset.productId;
      // Basic visual feedback:
      showToast('Added to cart');

      // Optionally, post to server endpoint to add to cart.
      // Uncomment and adjust URL if you have an endpoint:
      /*
      try {
        const res = await fetch('/ClientCart/AddToCart', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ productId: id, quantity: 1 })
        });
        if (res.ok) showToast('Added to cart');
        else showToast('Add failed');
      } catch (err) {
        showToast('Add failed');
      }
      */
    });
  });

  // Toast helper
  function showToast(text) {
    const t = document.createElement('div');
    t.textContent = text;
    t.style.position = 'fixed';
    t.style.right = '20px';
    t.style.bottom = '20px';
    t.style.background = 'rgba(44,44,44,0.9)';
    t.style.color = '#fff';
    t.style.padding = '10px 14px';
    t.style.borderRadius = '8px';
    t.style.zIndex = 9999;
    t.style.fontSize = '14px';
    document.body.appendChild(t);
    setTimeout(() => {
      t.style.transition = 'opacity .4s';
      t.style.opacity = '0';
      setTimeout(() => document.body.removeChild(t), 420);
    }, 1400);
  }

  // Search prompt handler (simple fallback for site without a search UI)
  var searchBtn = document.getElementById('site-search');
  if (searchBtn) {
    searchBtn.addEventListener('click', function (e) {
      e.preventDefault();
      var q = prompt('Search products...');
      if (q && q.trim().length > 0) {
        window.location.href = '/ClientProduct?searchTerm=' + encodeURIComponent(q.trim());
      }
    });
  }
});