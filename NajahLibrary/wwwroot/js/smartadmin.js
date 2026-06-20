// Najah Library — Main JavaScript

document.addEventListener('DOMContentLoaded', () => {
    initAOS();
    initNavbarScroll();
    initHeroParticles();
    initCounters();
    initToasts();
});

function initAOS() {
    if (typeof AOS !== 'undefined') {
        AOS.init({ duration: 700, easing: 'ease-out-cubic', once: true, offset: 60 });
    }
}

function initNavbarScroll() {
    const nav = document.getElementById('mainNav');
    if (!nav) return;
    window.addEventListener('scroll', () => {
        nav.classList.toggle('scrolled', window.scrollY > 50);
    });
}

function initHeroParticles() {
    const canvas = document.getElementById('heroParticles');
    if (!canvas) return;

    const c = document.createElement('canvas');
    canvas.appendChild(c);
    const ctx = c.getContext('2d');
    let particles = [];

    function resize() {
        c.width = canvas.offsetWidth;
        c.height = canvas.offsetHeight;
    }
    window.addEventListener('resize', resize);
    resize();

    for (let i = 0; i < 60; i++) {
        particles.push({
            x: Math.random() * c.width,
            y: Math.random() * c.height,
            r: Math.random() * 2 + 0.5,
            vx: (Math.random() - 0.5) * 0.4,
            vy: -Math.random() * 0.6 - 0.2,
            opacity: Math.random() * 0.4 + 0.1,
            color: Math.random() > 0.6 ? '#C41E3A' : Math.random() > 0.5 ? '#C09000' : '#fff'
        });
    }

    function animate() {
        ctx.clearRect(0, 0, c.width, c.height);
        particles.forEach(p => {
            ctx.beginPath();
            ctx.arc(p.x, p.y, p.r, 0, Math.PI * 2);
            ctx.fillStyle = p.color;
            ctx.globalAlpha = p.opacity;
            ctx.fill();
            p.x += p.vx;
            p.y += p.vy;
            if (p.y < -5) { p.y = c.height + 5; p.x = Math.random() * c.width; }
            if (p.x < -5) p.x = c.width + 5;
            if (p.x > c.width + 5) p.x = -5;
        });
        ctx.globalAlpha = 1;
        requestAnimationFrame(animate);
    }
    animate();
}

function initCounters() {
    const counters = document.querySelectorAll('.counter');
    if (!counters.length) return;

    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const el = entry.target;
                const target = parseInt(el.dataset.target) || 0;
                let count = 0;
                const duration = 1500;
                const step = target / (duration / 16);
                const timer = setInterval(() => {
                    count = Math.min(count + step, target);
                    el.textContent = Math.floor(count).toLocaleString('ar-MA');
                    if (count >= target) clearInterval(timer);
                }, 16);
                observer.unobserve(el);
            }
        });
    }, { threshold: 0.5 });

    counters.forEach(el => observer.observe(el));
}

function initToasts() {
    document.querySelectorAll('[data-sa-toast]').forEach(el => {
        showToast(el.dataset.saToastMsg, el.dataset.saToastType);
    });
}

window.showToast = function (message, type, duration) {
    if (!message) return;
    type     = type     || 'success';
    duration = duration !== undefined ? duration : 5000;

    const container = document.getElementById('toastContainer');
    if (!container) return;

    const colorMap = {
        success: 'bg-success text-white',
        error:   'bg-danger  text-white',
        warning: 'bg-warning',
        info:    'bg-info    text-white'
    };
    const iconMap = {
        success: 'fa-check-circle',
        error:   'fa-times-circle',
        warning: 'fa-exclamation-triangle',
        info:    'fa-info-circle'
    };
    const closeWhite = (type !== 'warning') ? 'btn-close-white' : '';

    const el = document.createElement('div');
    el.className = `toast sa-toast align-items-center border-0 ${colorMap[type] || colorMap.success}`;
    el.setAttribute('role', 'alert');
    el.innerHTML = `
        <div class="d-flex">
            <div class="toast-body">
                <i class="fas ${iconMap[type] || iconMap.info} me-2"></i>${message}
            </div>
            <button type="button" class="btn-close ${closeWhite} me-2 m-auto" data-bs-dismiss="toast" aria-label="إغلاق"></button>
        </div>`;

    container.appendChild(el);
    new bootstrap.Toast(el, { delay: duration }).show();
    el.addEventListener('hidden.bs.toast', () => el.remove());
};
