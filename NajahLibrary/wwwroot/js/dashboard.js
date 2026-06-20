/**
 * dashboard.js — Dashboard charts and real-time updates
 */
(function () {
    'use strict';

    // ---- KPI Counter Animation ----
    document.querySelectorAll('.counter[data-target]').forEach(el => {
        const target = parseFloat(el.dataset.target);
        if (isNaN(target)) return;
        const duration = 1200;
        const start = performance.now();
        function step(now) {
            const p = Math.min((now - start) / duration, 1);
            const eased = 1 - Math.pow(1 - p, 3);
            const val = eased * target;
            el.textContent = val >= 1000
                ? val.toLocaleString('ar-SA', { maximumFractionDigits: 0 })
                : val.toLocaleString('ar-SA', { minimumFractionDigits: 0, maximumFractionDigits: 0 });
            if (p < 1) requestAnimationFrame(step);
        }
        requestAnimationFrame(step);
    });

    // ---- Chart Defaults ----
    const COLORS = {
        blue: '#1a3c5e',
        gold: '#e8a020',
        green: '#10b981',
        purple: '#8b5cf6',
        red: '#ef4444',
        sky: '#0ea5e9'
    };
    const colorList = Object.values(COLORS);

    // ---- Sales Chart ----
    const salesCtx = document.getElementById('salesChart');
    let salesChart;

    async function loadSalesChart(period = 'month') {
        try {
            const res = await fetch(`/api/dashboard/sales-chart?period=${period}`);
            const data = await res.json();

            if (salesChart) salesChart.destroy();

            salesChart = new Chart(salesCtx, {
                type: 'line',
                data: {
                    labels: data.labels,
                    datasets: [{
                        label: 'المبيعات (ر.س)',
                        data: data.data,
                        borderColor: COLORS.blue,
                        backgroundColor: 'rgba(26,60,94,0.08)',
                        borderWidth: 2.5,
                        fill: true,
                        tension: 0.4,
                        pointBackgroundColor: COLORS.gold,
                        pointBorderColor: '#fff',
                        pointBorderWidth: 2,
                        pointRadius: 5,
                        pointHoverRadius: 7
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: { display: false },
                        tooltip: {
                            rtl: true,
                            bodyFont: { family: 'Cairo' },
                            titleFont: { family: 'Cairo' },
                            callbacks: {
                                label: ctx => ` ${ctx.parsed.y.toLocaleString('ar-SA')} ر.س`
                            }
                        }
                    },
                    scales: {
                        x: {
                            grid: { display: false },
                            ticks: { font: { family: 'Cairo', size: 11 } }
                        },
                        y: {
                            grid: { color: '#f1f5f9' },
                            ticks: {
                                font: { family: 'Cairo', size: 11 },
                                callback: v => v.toLocaleString('ar-SA')
                            }
                        }
                    }
                }
            });
        } catch (e) {
            console.warn('Sales chart load failed:', e);
        }
    }

    if (salesCtx) {
        loadSalesChart();
        document.querySelectorAll('.chart-tab').forEach(btn => {
            btn.addEventListener('click', () => {
                document.querySelectorAll('.chart-tab').forEach(b => b.classList.remove('active'));
                btn.classList.add('active');
                loadSalesChart(btn.dataset.period);
            });
        });
    }

    // ---- Category (Donut) Chart ----
    const catCtx = document.getElementById('categoryChart');
    const catLegend = document.getElementById('categoryLegend');

    async function loadCategoryChart() {
        try {
            const res = await fetch('/api/dashboard/categories');
            const data = await res.json();
            if (!catCtx || !data.length) return;

            new Chart(catCtx, {
                type: 'doughnut',
                data: {
                    labels: data.map(d => d.name),
                    datasets: [{
                        data: data.map(d => d.count),
                        backgroundColor: colorList.slice(0, data.length),
                        borderWidth: 0,
                        hoverOffset: 6
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    cutout: '70%',
                    plugins: {
                        legend: { display: false },
                        tooltip: {
                            bodyFont: { family: 'Cairo' },
                            callbacks: { label: ctx => ` ${ctx.parsed} منتج` }
                        }
                    }
                }
            });

            if (catLegend) {
                catLegend.innerHTML = data.map((d, i) => `
                    <div style="display:flex;align-items:center;gap:8px;font-size:0.8rem;">
                        <span style="width:10px;height:10px;border-radius:50%;background:${colorList[i]};flex-shrink:0"></span>
                        <span style="flex:1;color:#64748b;">${d.name}</span>
                        <strong>${d.count}</strong>
                    </div>
                `).join('');
            }
        } catch (e) {
            console.warn('Category chart load failed:', e);
        }
    }

    if (catCtx) loadCategoryChart();

    // ---- Order Filtering ----
    const statusFilter = document.getElementById('orderStatusFilter');
    const ordersBody = document.getElementById('ordersBody');
    const totalRecords = document.querySelector('.total-records');
    const paginationEl = document.getElementById('ordersPagination');
    let currentPage = 1;
    const pageSize = 8;

    async function loadOrders(page = 1, status = '') {
        if (!ordersBody) return;
        try {
            const url = `/api/orders?page=${page}&pageSize=${pageSize}${status ? `&status=${status}` : ''}`;
            const res = await fetch(url);
            const data = await res.json();

            ordersBody.innerHTML = data.orders.map(o => `
                <tr>
                    <td><span class="order-num">${o.orderNumber}</span></td>
                    <td>
                        <div class="customer-cell">
                            <div class="avatar-sm">${o.customerAvatar}</div>
                            <span>${o.customerName}</span>
                        </div>
                    </td>
                    <td><strong>${parseFloat(o.totalAmount).toLocaleString('ar-SA', {minimumFractionDigits:2})}</strong> ر.س</td>
                    <td><span class="status-badge ${o.statusClass}">${o.status}</span></td>
                    <td>${o.createdAt}</td>
                </tr>
            `).join('');

            if (totalRecords) totalRecords.textContent = `إجمالي: ${data.totalCount} طلب`;
            renderPagination(data.totalPages, page);
        } catch (e) {
            console.warn('Orders load failed:', e);
        }
    }

    function renderPagination(totalPages, current) {
        if (!paginationEl) return;
        paginationEl.innerHTML = '';
        for (let i = 1; i <= Math.min(totalPages, 6); i++) {
            const btn = document.createElement('button');
            btn.className = `page-btn ${i === current ? 'active' : ''}`;
            btn.textContent = i;
            btn.addEventListener('click', () => {
                currentPage = i;
                loadOrders(i, statusFilter?.value || '');
            });
            paginationEl.appendChild(btn);
        }
    }

    if (statusFilter) {
        statusFilter.addEventListener('change', () => {
            currentPage = 1;
            loadOrders(1, statusFilter.value);
        });
    }

    // ---- Real-time refresh every 30s ----
    setInterval(() => {
        if (document.visibilityState === 'visible') {
            loadOrders(currentPage, statusFilter?.value || '');
        }
    }, 30000);
})();
