// Product Catalog AJAX and Live Search

(() => {

    if (!document.getElementById('productCatalog')) return;

    let searchTimer;
    let activeRequest;

    // Generate URL using form values
    function formUrl(form) {

        const url = new URL(form.action, window.location.href);

        url.search = '';

        for (const [key, value] of new FormData(form)) {

            if (typeof value === 'string' && value !== '') {

                url.searchParams.set(key, value);

            }
        }

        return url;
    }

    // Include current search value
    function includeSearch(url) {

        const search = document.getElementById('productSearch');

        if (search instanceof HTMLInputElement) {

            if (search.value) {

                url.searchParams.set('search', search.value);

            }
            else {

                url.searchParams.delete('search');

            }
        }

        return url;
    }

    // AJAX function
    async function loadProducts(url, historyMode = 'push') {

        clearTimeout(searchTimer);

        if (activeRequest) {

            activeRequest.abort();

        }

        const request = new AbortController();

        activeRequest = request;

        try {

            // Send AJAX request to Controller
            const response = await fetch(url, {

                headers: {
                    'X-Requested-With': 'XMLHttpRequest'
                },

                signal: request.signal,

                cache: 'no-store'

            });

            if (!response.ok) {

                throw new Error('Unable to load products.');

            }

            const html = await response.text();

            if (request.signal.aborted) return;

            const page = new DOMParser()
                .parseFromString(html, 'text/html');

            const updatedCatalog =
                page.getElementById('productCatalog');

            const currentCatalog =
                document.getElementById('productCatalog');

            if (!updatedCatalog || !currentCatalog) {

                throw new Error('Product catalog was not returned.');

            }

            // Maintain cursor position during live search
            const search =
                document.getElementById('productSearch');

            const focused =
                search instanceof HTMLInputElement &&
                document.activeElement === search;

            const start = focused ? search.selectionStart : null;

            const end = focused ? search.selectionEnd : null;

            // Update catalog without refreshing the page
            currentCatalog.replaceWith(updatedCatalog);

            if (focused) {

                const newSearch =
                    document.getElementById('productSearch');

                if (newSearch instanceof HTMLInputElement) {

                    newSearch.focus({
                        preventScroll: true
                    });

                    if (start !== null && end !== null) {

                        newSearch.setSelectionRange(start, end);

                    }
                }
            }

            // Update browser URL without refreshing
            if (historyMode === 'replace') {

                history.replaceState(null, '', url);

            }
            else if (historyMode === 'push') {

                history.pushState(null, '', url);

            }

        }
        catch (error) {

            if (request.signal.aborted) return;

            const message =
                document.getElementById('catalogError');

            if (message) {

                message.textContent =
                    'Unable to load products. Please try again.';

                message.classList.remove('d-none');

            }

            console.error(error);

        }
    }

    // Live Search
    document.addEventListener('input', event => {

        const input = event.target;

        if (!(input instanceof HTMLInputElement)
            || input.id !== 'productSearch') {

            return;

        }

        clearTimeout(searchTimer);

        if (activeRequest) {

            activeRequest.abort();

        }

        // Wait 300 milliseconds after typing
        searchTimer = setTimeout(() => {

            if (input.form) {

                loadProducts(
                    formUrl(input.form),
                    'replace'
                );

            }

        }, 300);

    });

    // Search Form Submission
    document.addEventListener('submit', event => {

        const form = event.target;

        if (!(form instanceof HTMLFormElement)) return;

        if (form.id !== 'productSearchForm'
            && form.id !== 'priceFilterForm') {

            return;

        }

        event.preventDefault();

        loadProducts(
            includeSearch(formUrl(form))
        );

    });

    // Price Range Filtering
    document.addEventListener('change', event => {

        const select = event.target;

        if (select instanceof HTMLSelectElement
            && select.id === 'priceRange'
            && select.form) {

            loadProducts(
                includeSearch(formUrl(select.form))
            );

        }

    });

    // Category, Gender, Sorting and Pagination
    document.addEventListener('click', event => {

        if (!(event.target instanceof Element)) return;

        const link = event.target.closest(
            '#productCatalog a[data-catalog-link]'
        );

        if (!(link instanceof HTMLAnchorElement)) return;

        if (event.button !== 0
            || event.ctrlKey
            || event.metaKey
            || event.shiftKey
            || event.altKey) {

            return;

        }

        event.preventDefault();

        if (link.closest('.disabled')) return;

        const url = new URL(link.href);

        if (!link.hasAttribute('data-clear-filters')) {

            const previousSearch =
                url.searchParams.get('search') || '';

            includeSearch(url);

            if ((url.searchParams.get('search') || '')
                !== previousSearch) {

                url.searchParams.delete('page');

            }
        }

        loadProducts(url);

    });

    // Browser Back and Forward Buttons
    window.addEventListener('popstate', () => {

        loadProducts(
            new URL(window.location.href),
            'none'
        );

    });

})();