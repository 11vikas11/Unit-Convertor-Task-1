document.addEventListener('DOMContentLoaded', () => {
    // DOM Elements
    const categorySelect = document.getElementById('category-select');
    const valueInput = document.getElementById('value-input');
    const fromSelect = document.getElementById('from-select');
    const toSelect = document.getElementById('to-select');
    const swapBtn = document.getElementById('swap-btn');
    const convertBtn = document.getElementById('convert-btn');
    const categoryBadge = document.getElementById('category-badge');
    
    // Result elements
    const resultBox = document.getElementById('result-box');
    const resultPlaceholder = resultBox.querySelector('.result-placeholder');
    const resultContent = resultBox.querySelector('.result-content');
    const resSourceVal = document.getElementById('res-source-val');
    const resSourceUnit = document.getElementById('res-source-unit');
    const resVal = document.getElementById('res-val');
    const resUnit = document.getElementById('res-unit');
    const resFormula = document.getElementById('res-formula');

    // Units table elements
    const unitsTableBody = document.getElementById('units-table-body');
    const tabButtons = document.querySelectorAll('.tab-btn');

    // State Variables
    let allUnits = [];
    let categories = [];
    let currentCategory = '';

    // API Base URL (relative as we serve static files from API host)
    const API_BASE = '/api';

    // 1. Initial Data Load
    async function initializeApp() {
        try {
            // Fetch categories and all units in parallel
            const [categoriesRes, unitsRes] = await Promise.all([
                fetch(`${API_BASE}/units/categories`),
                fetch(`${API_BASE}/units`)
            ]);

            if (!categoriesRes.ok || !unitsRes.ok) {
                throw new Error('Failed to load initial metadata from the API.');
            }

            categories = await categoriesRes.json();
            allUnits = await unitsRes.json();

            // Populate category select dropdown
            populateCategories();

            // Populate supported units reference table
            populateUnitsTable('all');

            // Set up events
            setupEventListeners();

        } catch (error) {
            console.error('Initialization error:', error);
            unitsTableBody.innerHTML = `<tr><td colspan="5" class="loading-td" style="color: #ef4444;">Error connecting to API server: ${error.message}</td></tr>`;
        }
    }

    // Populate Category Dropdown
    function populateCategories() {
        categorySelect.innerHTML = '<option value="" disabled selected>Select category...</option>';
        categories.forEach(cat => {
            const option = document.createElement('option');
            option.value = cat;
            option.textContent = cat;
            categorySelect.appendChild(option);
        });
    }

    // Populate Units Table Reference
    function populateUnitsTable(filterCategory) {
        unitsTableBody.innerHTML = '';
        
        let filtered = allUnits;
        if (filterCategory !== 'all') {
            filtered = allUnits.filter(u => u.category.toLowerCase() === filterCategory.toLowerCase());
        }

        if (filtered.length === 0) {
            unitsTableBody.innerHTML = `<tr><td colspan="5" class="loading-td">No units found for this category.</td></tr>`;
            return;
        }

        filtered.forEach(unit => {
            const row = document.createElement('tr');
            
            // Format scale/offset nicely
            const scaleText = Number.isInteger(unit.scale) ? unit.scale : unit.scale.toFixed(6).replace(/\.?0+$/, "");
            const offsetText = Number.isInteger(unit.offset) ? unit.offset : unit.offset.toFixed(6).replace(/\.?0+$/, "");

            row.innerHTML = `
                <td><code>${escapeHtml(unit.code)}</code></td>
                <td>${escapeHtml(unit.name)}</td>
                <td><span class="badge">${escapeHtml(unit.category)}</span></td>
                <td>${scaleText}</td>
                <td>${offsetText}</td>
            `;
            unitsTableBody.appendChild(row);
        });
    }

    // Populate From/To dropdowns when category changes
    function handleCategoryChange(e) {
        currentCategory = e.target.value;
        categoryBadge.textContent = currentCategory;
        categoryBadge.classList.add('active');

        // Filter units for the selected category
        const categoryUnits = allUnits.filter(u => u.category === currentCategory);

        // Populate From Dropdown
        fromSelect.innerHTML = '';
        toSelect.innerHTML = '';

        categoryUnits.forEach((unit, idx) => {
            const optFrom = document.createElement('option');
            optFrom.value = unit.code;
            optFrom.textContent = `${unit.name} (${unit.code})`;
            fromSelect.appendChild(optFrom);

            const optTo = document.createElement('option');
            optTo.value = unit.code;
            optTo.textContent = `${unit.name} (${unit.code})`;
            toSelect.appendChild(optTo);
        });

        // Set default selections (From = first unit, To = second unit if exists)
        if (categoryUnits.length > 0) {
            fromSelect.selectedIndex = 0;
            fromSelect.disabled = false;
            
            toSelect.selectedIndex = categoryUnits.length > 1 ? 1 : 0;
            toSelect.disabled = false;

            swapBtn.disabled = false;
            convertBtn.disabled = false;
            valueInput.disabled = false;

            // Trigger conversion immediately on category change
            performConversion();
        }
    }

    // Send Conversion Request
    async function performConversion() {
        const val = parseFloat(valueInput.value);
        if (isNaN(val)) {
            showResultPlaceholder('Please enter a valid numeric value');
            return;
        }

        const from = fromSelect.value;
        const to = toSelect.value;
        if (!from || !to) return;

        try {
            // We'll use the GET endpoint for immediate, fast retrieval
            const res = await fetch(`${API_BASE}/conversions/convert?value=${val}&from=${encodeURIComponent(from)}&to=${encodeURIComponent(to)}`);
            
            if (!res.ok) {
                const errData = await res.json();
                throw new Error(errData.detail || 'Conversion failed');
            }

            const data = await res.json();
            displayResult(data);

        } catch (error) {
            console.error('Conversion error:', error);
            showResultPlaceholder(`Error: ${error.message}`);
        }
    }

    // Display Result in Box
    function displayResult(data) {
        resultPlaceholder.classList.add('hidden');
        resultContent.classList.remove('hidden');

        resSourceVal.textContent = data.sourceValue;
        resSourceUnit.textContent = data.from;
        
        // Format decimal precision (e.g. 5 decimal places unless it's an integer)
        const resultFormatted = Number.isInteger(data.result) ? data.result : parseFloat(data.result.toFixed(6));
        resVal.textContent = resultFormatted;
        resUnit.textContent = data.to;

        // Display Formula Help
        const fromUnit = allUnits.find(u => u.code === data.from);
        const toUnit = allUnits.find(u => u.code === data.to);

        if (fromUnit && toUnit) {
            if (currentCategory === 'Temperature') {
                resFormula.textContent = `Conversion uses temperature offset calculations: C = (value * scale) + offset`;
            } else {
                const ratio = fromUnit.scale / toUnit.scale;
                const ratioText = ratio.toFixed(6).replace(/\.?0+$/, "");
                resFormula.textContent = `Formula: Multiply by ${ratioText} (${fromUnit.name} to ${toUnit.name})`;
            }
        }
    }

    function showResultPlaceholder(text) {
        resultPlaceholder.textContent = text;
        resultPlaceholder.classList.remove('hidden');
        resultContent.classList.add('hidden');
    }

    // Swap selected units
    function handleSwap() {
        const temp = fromSelect.value;
        fromSelect.value = toSelect.value;
        toSelect.value = temp;
        performConversion();
    }

    // Set up listeners
    function setupEventListeners() {
        categorySelect.addEventListener('change', handleCategoryChange);
        valueInput.addEventListener('input', debounce(performConversion, 250));
        fromSelect.addEventListener('change', performConversion);
        toSelect.addEventListener('change', performConversion);
        swapBtn.addEventListener('click', handleSwap);
        convertBtn.addEventListener('click', performConversion);

        // Reference Table Tab Buttons
        tabButtons.forEach(btn => {
            btn.addEventListener('click', (e) => {
                tabButtons.forEach(b => b.classList.remove('active'));
                btn.classList.add('active');
                populateUnitsTable(btn.getAttribute('data-tab'));
            });
        });
    }

    // Utilities
    function escapeHtml(str) {
        return str.replace(/&/g, "&amp;")
                  .replace(/</g, "&lt;")
                  .replace(/>/g, "&gt;")
                  .replace(/"/g, "&quot;")
                  .replace(/'/g, "&#039;");
    }

    function debounce(func, wait) {
        let timeout;
        return function(...args) {
            clearTimeout(timeout);
            timeout = setTimeout(() => func.apply(this, args), wait);
        };
    }

    // Launch
    initializeApp();
});
