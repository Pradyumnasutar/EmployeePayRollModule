const API_BASE = '/api';

const monthSelect = document.getElementById('monthSelect');
const yearInput = document.getElementById('yearInput');
const runPayrollBtn = document.getElementById('runPayrollBtn');
const loadPayrollBtn = document.getElementById('loadPayrollBtn');
const statusMessage = document.getElementById('statusMessage');
const loadingIndicator = document.getElementById('loadingIndicator');
const summarySection = document.getElementById('summarySection');
const payrollTableBody = document.getElementById('payrollTableBody');
const paginationControls = document.getElementById('paginationControls');
const prevPageBtn = document.getElementById('prevPageBtn');
const nextPageBtn = document.getElementById('nextPageBtn');
const pageInfo = document.getElementById('pageInfo');
const payslipModal = document.getElementById('payslipModal');
const payslipContent = document.getElementById('payslipContent');
const closeModalBtn = document.getElementById('closeModalBtn');
const printPayslipBtn = document.getElementById('printPayslipBtn');

let currentRunId = null;
let currentPage = 1;
let totalPages = 1;
const pageSize = 5;

const monthNames = [
    'January', 'February', 'March', 'April', 'May', 'June',
    'July', 'August', 'September', 'October', 'November', 'December'
];

function initMonthDropdown() {
    monthNames.forEach((name, index) => {
        const option = document.createElement('option');
        option.value = index + 1;
        option.textContent = name;
        if (index + 1 === 6) {
            option.selected = true;
        }
        monthSelect.appendChild(option);
    });
}

function formatCurrency(amount) {
    return new Intl.NumberFormat('en-IN', {
        style: 'currency',
        currency: 'INR',
        maximumFractionDigits: 2
    }).format(amount);
}

function showStatus(message, type = 'info') {
    statusMessage.textContent = message;
    statusMessage.className = `status ${type}`;
    statusMessage.classList.remove('hidden');
}

function hideStatus() {
    statusMessage.classList.add('hidden');
}

function setLoading(isLoading) {
    loadingIndicator.classList.toggle('hidden', !isLoading);
    runPayrollBtn.disabled = isLoading;
    loadPayrollBtn.disabled = isLoading;
}

async function apiRequest(url, options = {}) {
    const response = await fetch(url, {
        headers: {
            'Content-Type': 'application/json',
            ...(options.headers || {})
        },
        ...options
    });

    let payload = null;
    const contentType = response.headers.get('content-type');
    if (contentType && contentType.includes('application/json')) {
        payload = await response.json();
    }

    if (!response.ok) {
        const message = payload?.message || payload?.title || `Request failed with status ${response.status}`;
        const error = new Error(message);
        error.status = response.status;
        throw error;
    }

    return payload;
}

function renderSummary(data) {
    summarySection.classList.remove('hidden');
    document.getElementById('summaryRunId').textContent = data.payrollRunId;
    document.getElementById('summaryPeriod').textContent = `${monthNames[data.month - 1]} ${data.year}`;
    document.getElementById('summaryEmployees').textContent = data.employeeCount;
    document.getElementById('summaryTotalNet').textContent = formatCurrency(data.totalNetPay);
}

function renderTable(items) {
    if (!items || items.length === 0) {
        payrollTableBody.innerHTML = `
            <tr>
                <td colspan="10" class="empty-state">No payroll line items found.</td>
            </tr>`;
        return;
    }

    payrollTableBody.innerHTML = items.map(item => `
        <tr>
            <td>${item.employeeId}</td>
            <td>${item.name}</td>
            <td class="amount">${formatCurrency(item.basicSalary)}</td>
            <td>${item.workingDays}</td>
            <td>${item.daysPresent}</td>
            <td class="amount">${formatCurrency(item.grossPay)}</td>
            <td class="amount">${formatCurrency(item.pfDeduction)}</td>
            <td class="amount">${formatCurrency(item.professionalTax)}</td>
            <td class="amount">${formatCurrency(item.netPay)}</td>
            <td>
                <button class="btn secondary" data-employee-id="${item.employeeId}" data-action="view-slip">
                    View Payslip
                </button>
            </td>
        </tr>
    `).join('');
}

function updatePagination(pagination) {
    if (!pagination || pagination.totalCount <= pageSize) {
        paginationControls.classList.add('hidden');
        return;
    }

    currentPage = pagination.page;
    totalPages = pagination.totalPages;
    pageInfo.textContent = `Page ${currentPage} of ${totalPages}`;
    prevPageBtn.disabled = currentPage <= 1;
    nextPageBtn.disabled = currentPage >= totalPages;
    paginationControls.classList.remove('hidden');
}

async function loadPayroll(page = 1) {
    const month = Number(monthSelect.value);
    const year = Number(yearInput.value);

    setLoading(true);
    hideStatus();

    try {
        const data = await apiRequest(`${API_BASE}/payroll/${month}/${year}?page=${page}&pageSize=${pageSize}`);
        currentRunId = data.payrollRunId;
        currentPage = data.pagination.page;
        totalPages = data.pagination.totalPages;

        renderSummary(data);
        renderTable(data.items);
        updatePagination(data.pagination);
        showStatus(`Loaded payroll for ${monthNames[month - 1]} ${year}.`, 'success');
    } catch (error) {
        if (error.status === 404) {
            summarySection.classList.add('hidden');
            payrollTableBody.innerHTML = `
                <tr>
                    <td colspan="10" class="empty-state">No payroll run exists for this period yet.</td>
                </tr>`;
            paginationControls.classList.add('hidden');
            showStatus(error.message, 'info');
        } else {
            showStatus(error.message, 'error');
        }
    } finally {
        setLoading(false);
    }
}

async function runPayroll() {
    const month = Number(monthSelect.value);
    const year = Number(yearInput.value);

    setLoading(true);
    hideStatus();

    try {
        const data = await apiRequest(`${API_BASE}/payroll/run`, {
            method: 'POST',
            body: JSON.stringify({ month, year })
        });

        currentRunId = data.payrollRunId;
        renderSummary(data);
        renderTable(data.items);
        paginationControls.classList.add('hidden');
        showStatus(`Payroll run created successfully for ${monthNames[month - 1]} ${year}.`, 'success');
    } catch (error) {
        const type = error.status === 409 ? 'error' : 'error';
        showStatus(error.message, type);
    } finally {
        setLoading(false);
    }
}

async function viewPayslip(employeeId) {
    if (!currentRunId) {
        showStatus('Load a payroll run before viewing a payslip.', 'error');
        return;
    }

    setLoading(true);

    try {
        const slip = await apiRequest(`${API_BASE}/payroll/${currentRunId}/slip/${employeeId}`);
        payslipContent.innerHTML = `
            <p><strong>${slip.name}</strong> — ${slip.departmentName}</p>
            <p>Period: ${monthNames[slip.month - 1]} ${slip.year}</p>
            <div class="payslip-grid">
                <div><span>Employee ID</span><strong>${slip.employeeId}</strong></div>
                <div><span>Basic Salary</span><strong>${formatCurrency(slip.basicSalary)}</strong></div>
                <div><span>Working Days</span><strong>${slip.workingDays}</strong></div>
                <div><span>Days Present</span><strong>${slip.daysPresent}</strong></div>
                <div><span>Gross Pay</span><strong>${formatCurrency(slip.grossPay)}</strong></div>
                <div><span>PF Deduction</span><strong>${formatCurrency(slip.pfDeduction)}</strong></div>
                <div><span>Professional Tax</span><strong>${formatCurrency(slip.professionalTax)}</strong></div>
                <div><span>Net Pay</span><strong>${formatCurrency(slip.netPay)}</strong></div>
            </div>`;

        payslipModal.classList.remove('hidden');
        payslipModal.setAttribute('aria-hidden', 'false');
    } catch (error) {
        showStatus(error.message, 'error');
    } finally {
        setLoading(false);
    }
}

function closeModal() {
    payslipModal.classList.add('hidden');
    payslipModal.setAttribute('aria-hidden', 'true');
}

runPayrollBtn.addEventListener('click', runPayroll);
loadPayrollBtn.addEventListener('click', () => loadPayroll(1));
prevPageBtn.addEventListener('click', () => loadPayroll(currentPage - 1));
nextPageBtn.addEventListener('click', () => loadPayroll(currentPage + 1));
closeModalBtn.addEventListener('click', closeModal);
printPayslipBtn.addEventListener('click', () => window.print());

payrollTableBody.addEventListener('click', (event) => {
    const button = event.target.closest('[data-action="view-slip"]');
    if (!button) return;
    viewPayslip(Number(button.dataset.employeeId));
});

payslipModal.addEventListener('click', (event) => {
    if (event.target === payslipModal) {
        closeModal();
    }
});

initMonthDropdown();
