/**
 * home.js — Landing page interactions
 *
 * Product cards and category cards have NO animate-on-scroll CSS class,
 * so GSAP can freely animate them from opacity:0 → opacity:1 without conflicts.
 */
(function () {
    'use strict';

    // ---- GSAP + ScrollTrigger animations ----
    if (typeof gsap !== 'undefined' && typeof ScrollTrigger !== 'undefined') {
        gsap.registerPlugin(ScrollTrigger);

        // Category cards — stagger from bottom
        const catCards = gsap.utils.toArray('.category-card');
        if (catCards.length) {
            gsap.from(catCards, {
                scrollTrigger: { trigger: '.categories-grid', start: 'top 85%', once: true },
                opacity: 0,
                y: 30,
                scale: 0.95,
                duration: 0.5,
                stagger: 0.07,
                ease: 'back.out(1.4)'
            });
        }

        // Product cards — stagger from bottom
        const prodCards = gsap.utils.toArray('.product-card');
        if (prodCards.length) {
            gsap.from(prodCards, {
                scrollTrigger: { trigger: '.products-grid', start: 'top 85%', once: true },
                opacity: 0,
                y: 40,
                duration: 0.55,
                stagger: 0.08,
                ease: 'power2.out'
            });
        }
    }

    // ---- Product Filter ----
    // product cards now carry data-category="<categoryId>" (integer as string)
    // filter buttons carry data-filter="all" OR data-category="<categoryId>"
    const filterBtns  = document.querySelectorAll('.filter-btn');
    const productCards = document.querySelectorAll('.product-card');

    filterBtns.forEach(btn => {
        btn.addEventListener('click', function () {
            filterBtns.forEach(b => b.classList.remove('active'));
            this.classList.add('active');

            const isAll     = this.dataset.filter === 'all';
            const catId     = this.dataset.category; // e.g. "2"

            productCards.forEach(card => {
                const show = isAll || card.dataset.category === catId;
                card.style.display = show ? '' : 'none';

                if (show && typeof gsap !== 'undefined') {
                    gsap.fromTo(card,
                        { opacity: 0, y: 15 },
                        { opacity: 1, y: 0, duration: 0.35, ease: 'power2.out' }
                    );
                }
            });
        });
    });

    // ---- 3D Tilt on product cards (desktop only) ----
    if (window.innerWidth > 900 && !window.matchMedia('(prefers-reduced-motion: reduce)').matches) {
        productCards.forEach(card => {
            card.addEventListener('mousemove', (e) => {
                const rect = card.getBoundingClientRect();
                const x = (e.clientX - rect.left) / rect.width  - 0.5;
                const y = (e.clientY - rect.top)  / rect.height - 0.5;
                card.style.transform =
                    `perspective(900px) rotateY(${x * 8}deg) rotateX(${-y * 8}deg) translateY(-10px)`;
            });
            card.addEventListener('mouseleave', () => {
                card.style.transform = '';
            });
        });
    }
})();
