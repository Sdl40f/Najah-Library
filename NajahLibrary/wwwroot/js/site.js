/**
 * site.js — Global JS for مكتبي برو
 */
(function () {
    'use strict';

    // ---- Loading Screen ----
    // Use DOMContentLoaded (not window.load) so we don't wait for slow CDN scripts.
    // Also add a hard 2s cap so the screen never blocks forever.
    const loadingScreen = document.getElementById('loadingScreen');
    function hideLoading() {
        if (loadingScreen) loadingScreen.classList.add('hidden');
    }
    document.addEventListener('DOMContentLoaded', () => setTimeout(hideLoading, 600));
    setTimeout(hideLoading, 2000); // hard fallback

    // ---- Custom Cursor ----
    // Hide both elements until the first mousemove so they don't appear at (0,0).
    const dot  = document.getElementById('cursorDot');
    const ring = document.getElementById('cursorRing');
    if (dot && ring) {
        // Start hidden
        dot.style.opacity  = '0';
        ring.style.opacity = '0';

        let dotX = -100, dotY = -100;
        let ringX = -100, ringY = -100;
        let firstMove = false;

        document.addEventListener('mousemove', (e) => {
            dotX = e.clientX;
            dotY = e.clientY;
            dot.style.left = dotX + 'px';
            dot.style.top  = dotY + 'px';

            if (!firstMove) {
                firstMove = true;
                dot.style.opacity  = '1';
                ring.style.opacity = '0.5';
            }
        });

        function animRing() {
            ringX += (dotX - ringX) * 0.15;
            ringY += (dotY - ringY) * 0.15;
            ring.style.left = ringX + 'px';
            ring.style.top  = ringY + 'px';
            requestAnimationFrame(animRing);
        }
        animRing();

        document.querySelectorAll('a, button').forEach(el => {
            el.addEventListener('mouseenter', () => {
                ring.style.width  = '50px';
                ring.style.height = '50px';
                ring.style.opacity = '0.7';
            });
            el.addEventListener('mouseleave', () => {
                ring.style.width  = '36px';
                ring.style.height = '36px';
                ring.style.opacity = '0.5';
            });
        });
    }

    // ---- Navbar Scroll ----
    const nav = document.getElementById('mainNav');
    if (nav) {
        window.addEventListener('scroll', () => {
            nav.classList.toggle('scrolled', window.scrollY > 50);
        }, { passive: true });
    }

    // ---- Mobile Nav Toggle ----
    const toggle = document.getElementById('navToggle');
    const links  = document.getElementById('navLinks');
    if (toggle && links) {
        toggle.addEventListener('click', () => links.classList.toggle('open'));
        document.addEventListener('click', (e) => {
            if (!toggle.contains(e.target) && !links.contains(e.target)) {
                links.classList.remove('open');
            }
        });
    }

    // ---- Animate on Scroll (Intersection Observer) ----
    // Only for elements that are NOT handled by GSAP (feature cards, article cards, etc.)
    function initScrollObserver() {
        const scrollEls = document.querySelectorAll('.animate-on-scroll');
        if (!scrollEls.length) return;

        const observer = new IntersectionObserver((entries) => {
            entries.forEach((entry, i) => {
                if (entry.isIntersecting) {
                    setTimeout(() => entry.target.classList.add('visible'), i * 70);
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.08 }); // removed negative rootMargin that caused late triggering

        scrollEls.forEach(el => observer.observe(el));
    }
    initScrollObserver();

    // ---- Counter Animation ----
    function animateCounter(el) {
        const target = parseFloat(el.dataset.count || el.dataset.target);
        if (isNaN(target)) return;
        const duration = 1500;
        const start = performance.now();
        function step(now) {
            const progress = Math.min((now - start) / duration, 1);
            const eased    = 1 - Math.pow(1 - progress, 3);
            el.textContent = Math.floor(eased * target).toLocaleString('ar-SA');
            if (progress < 1) requestAnimationFrame(step);
        }
        requestAnimationFrame(step);
    }

    const counterEls = document.querySelectorAll('.stat-number[data-count]');
    if (counterEls.length) {
        const obs = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    animateCounter(entry.target);
                    obs.unobserve(entry.target);
                }
            });
        }, { threshold: 0.5 });
        counterEls.forEach(el => obs.observe(el));
    }

    // Also animate .counter[data-target] elements used in dashboard
    document.querySelectorAll('.counter[data-target]').forEach(el => {
        animateCounter(el);
    });

    // ---- Dashboard Sidebar Toggle ----
    const sidebarToggle = document.getElementById('sidebarToggle');
    const sidebarClose  = document.getElementById('sidebarClose');
    const sidebar       = document.getElementById('sidebar');
    if (sidebarToggle && sidebar) {
        sidebarToggle.addEventListener('click', () => sidebar.classList.toggle('open'));
    }
    if (sidebarClose && sidebar) {
        sidebarClose.addEventListener('click', () => sidebar.classList.remove('open'));
    }

    // ---- Topbar Clock ----
    const clock = document.getElementById('topbarClock');
    if (clock) {
        function updateClock() {
            clock.textContent = new Date().toLocaleTimeString('ar-SA', {
                hour: '2-digit', minute: '2-digit', second: '2-digit'
            });
        }
        updateClock();
        setInterval(updateClock, 1000);
    }

    // ---- Add to Cart ----
    // Exposed globally; btn element passed via onclick="addToCart(id, this)"
    window.addToCart = function (productId, btnEl) {
        if (btnEl) {
            btnEl.disabled = true;
            btnEl.innerHTML = '<i class="fa fa-spinner fa-spin"></i>';
        }
        setTimeout(() => {
            if (btnEl) {
                btnEl.disabled = false;
                btnEl.innerHTML = '<i class="fa fa-cart-plus"></i>';
            }
            showToast('تمت الإضافة إلى السلة! 🛒', 'success');
        }, 600);
    };

    // ---- Toast ----
    window.showToast = function showToast(msg, type) {
        const bg = type === 'success' ? '#10b981' : '#1a3c5e';
        const toast = document.createElement('div');
        toast.textContent = msg;
        Object.assign(toast.style, {
            position: 'fixed', bottom: '24px', left: '24px', zIndex: '9999',
            padding: '12px 24px', borderRadius: '10px',
            fontFamily: 'Cairo, sans-serif', fontSize: '0.9rem',
            fontWeight: '600', color: '#fff', background: bg,
            boxShadow: '0 8px 32px rgba(0,0,0,0.2)',
            animation: 'toastIn 0.3s ease', direction: 'rtl'
        });
        document.body.appendChild(toast);
        setTimeout(() => {
            toast.style.animation = 'toastOut 0.3s ease forwards';
            setTimeout(() => toast.remove(), 300);
        }, 2500);
    };

    // Inject toast keyframes once
    const style = document.createElement('style');
    style.textContent = `
        @keyframes toastIn  { from { opacity:0; transform:translateY(20px) } to { opacity:1; transform:translateY(0) } }
        @keyframes toastOut { from { opacity:1 } to { opacity:0; transform:translateY(20px) } }
    `;
    document.head.appendChild(style);
})();
