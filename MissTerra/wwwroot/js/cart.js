// ===============================
// MISSTERA CART MANAGER (FIXED)
// ===============================

window.cartManager = (function () {

    const DEBUG = true;

    function log(...args) {
        if (DEBUG) console.log("🛒 CART:", ...args);
    }

    // ===============================
    // SAFE PRODUCT ID EXTRACTION
    // ===============================
    function extractProductId(btn, passedId) {

        log("Extracting product ID...");
        log("Passed ID:", passedId);

        // METHOD 1 — direct parameter
        if (passedId && !isNaN(passedId))
            return Number(passedId);

        // METHOD 2 — data attribute
        if (btn?.dataset?.productId)
            return Number(btn.dataset.productId);

        // METHOD 3 — closest container
        const parent = btn.closest("[data-product-id]");
        if (parent?.dataset?.productId)
            return Number(parent.dataset.productId);

        // METHOD 4 — onclick parsing fallback
        const onclick = btn.getAttribute("onclick");
        if (onclick) {
            const match = onclick.match(/\d+/);
            if (match) return Number(match[0]);
        }

        // METHOD 5 — hidden input fallback
        const hidden = btn.closest("form")?.querySelector("input[name='productId']");
        if (hidden?.value)
            return Number(hidden.value);

        return 0;
    }

    // ===============================
    // ADD TO CART CORE
    // ===============================
    async function addToCart(productId, quantity = 1, btn = null) {

        const id = extractProductId(btn, productId);

        log("FINAL PRODUCT ID:", id);

        if (!id || id < 2) {
            console.error("❌ INVALID PRODUCT ID:", id);
            alert("Product ID error — check console");
            return;
        }

        try {

            btn?.classList.add("loading");

            const response = await fetch("/ClientCart/AddToCart", {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded"
                },
                body: `productId=${id}&quantity=${quantity}`
            });

            const data = await response.json();

            log("Server response:", data);
            
            if (data.success) {
                // ✅ Update cart count immediately
                updateCartCount(data.itemCount);
                
                // ✅ Show success toast
                showToast(data.message, "success");
                
                // ✅ Animate button
                animateSuccess(btn);
            } else {
                showToast(data.message, "error");
            }
        }
        catch (err) {
            console.error("Cart Error:", err);
            showToast("Network error", "error");
        }
        finally {
            btn?.classList.remove("loading");
        }
    }

    // ===============================
    // SHOW TOAST NOTIFICATION
    // ===============================
    function showToast(message, type = "success") {

        let container = document.getElementById("toast-container");
        
        // Create container if it doesn't exist
        if (!container) {
            container = document.createElement("div");
            container.id = "toast-container";
            container.className = "position-fixed top-0 end-0 p-3";
            container.style.cssText = "z-index: 9999; max-width: 350px;";
            document.body.appendChild(container);
        }

        const toast = document.createElement("div");
        
        toast.className = `toast align-items-center text-bg-${type} border-0 show mb-2`;
        toast.style.cssText = "background: " + (type === 'success' ? '#10b981' : '#ef4444') + "; color: white; border-radius: 8px;";

        toast.innerHTML = `
        <div class="d-flex">
            <div class="toast-body">
                ✅ ${message}
            </div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto"></button>
        </div>
        `;

        container.appendChild(toast);

        toast.querySelector("button").onclick = () => toast.remove();

        setTimeout(() => {
            if (toast.parentNode) {
                toast.style.animation = "fadeOut 0.3s ease";
                setTimeout(() => toast.remove(), 300);
            }
        }, 3000);
    }

    // ===============================
    // UPDATE CART COUNT IN NAVBAR
    // ===============================
    function updateCartCount(count) {

        console.log("🛒 Updating cart count →", count);

        // Method 1 — data-cart-count attribute
        const badges = document.querySelectorAll("[data-cart-count]");
        badges.forEach(el => {
            el.textContent = count;
            el.style.display = count > 0 ? "inline" : "none";
        });

        // Method 2 — id fallback
        const idBadge = document.getElementById("cart-count");
        if (idBadge) {
            idBadge.textContent = count;
            idBadge.style.display = count > 0 ? "inline" : "none";
        }

        // Method 3 — class fallback
        document.querySelectorAll(".cart-count-luxury, .cart-badge")
            .forEach(el => {
                el.textContent = count;
                el.style.display = count > 0 ? "flex" : "none";
            });

        // persist locally
        localStorage.setItem("cartCount", count);
    }

    // ===============================
    // DETAILS PAGE SUPPORT
    // ===============================
    function addToCartWithQuantity(productId, quantity, btn) {
        addToCart(productId, quantity, btn);
    }

    // ===============================
    // BUTTON FEEDBACK
    // ===============================
    function animateSuccess(btn) {
        if (!btn) return;

        const originalHtml = btn.innerHTML;
        btn.innerHTML = '<i class="bi bi-check-lg"></i>';
        btn.classList.add("added");
        
        setTimeout(() => {
            btn.innerHTML = originalHtml;
            btn.classList.remove("added");
        }, 1000);
    }

    // ===============================
    // GLOBAL EVENT DELEGATION (FIXED)
    // ===============================
    document.addEventListener("click", function (e) {

        // ✅ FIXED: Match BOTH quick-add-btn AND action-btn-shop.cart-btn
        const btn = e.target.closest(".quick-add-btn, .action-btn-shop.cart-btn");

        if (!btn) return;

        e.preventDefault();

        const productId = btn.dataset.productId;

        if (!productId) {
            console.error("❌ Button missing data-product-id");
            return;
        }

        addToCart(productId, 1, btn);
    });

    // ===============================
    // INITIALIZE ON PAGE LOAD
    // ===============================
    document.addEventListener("DOMContentLoaded", async () => {

        // Instant UI restore from localStorage
        const saved = localStorage.getItem("cartCount");
        if (saved) {
            updateCartCount(parseInt(saved));
        }

        // Sync with server (truth source)
        try {
            const res = await fetch("/ClientCart/GetCartCount");
            const data = await res.json();
            
            if (data && typeof data.count !== 'undefined') {
                updateCartCount(data.count);
            }
        }
        catch (err) {
            console.log("Could not sync cart count");
        }
    });

    // Add animation styles
    const style = document.createElement('style');
    style.textContent = `
        @keyframes fadeOut {
            from { opacity: 1; }
            to { opacity: 0; }
        }
        .quick-add-btn.loading, .action-btn-shop.loading {
            opacity: 0.7;
            cursor: wait;
        }
        .quick-add-btn.added, .action-btn-shop.added {
            background: #10b981 !important;
            color: white !important;
        }
    `;
    document.head.appendChild(style);

    return {
        addToCart,
        addToCartWithQuantity
    };

})();