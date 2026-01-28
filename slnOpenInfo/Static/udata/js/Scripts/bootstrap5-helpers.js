(function (window, document, bootstrap, $) {
    'use strict';

    if (!bootstrap) {
        return;
    }

    function toElement(target) {
        if (!target) {
            return null;
        }
        if (typeof target === 'string') {
            return document.querySelector(target);
        }
        if (target instanceof Element) {
            return target;
        }
        if ($ && target instanceof $) {
            return target.length ? target[0] : null;
        }
        return null;
    }

    function getOrCreateInstance(Constructor, element, options) {
        if (!element) {
            return null;
        }
        if (options) {
            var existing = Constructor.getInstance(element);
            if (existing) {
                existing.dispose();
            }
            return new Constructor(element, options);
        }
        return Constructor.getOrCreateInstance(element);
    }

    function showModal(target, options) {
        var element = toElement(target);
        var instance = getOrCreateInstance(bootstrap.Modal, element, options);
        if (instance) {
            instance.show();
        }
        return instance;
    }

    function hideModal(target) {
        var element = toElement(target);
        if (!element) {
            return;
        }
        var instance = bootstrap.Modal.getInstance(element) || new bootstrap.Modal(element);
        instance.hide();
    }

    var BUTTON_STATE_KEY = 'bs.button.original';

    function cacheButtonState(element) {
        if (!element) {
            return;
        }
        if (!element.dataset.buttonOriginalHtml) {
            element.dataset.buttonOriginalHtml = element.innerHTML;
        }
        if (!element.dataset.buttonOriginalValue) {
            element.dataset.buttonOriginalValue = element.value;
        }
    }

    function setButtonLoading(target, text) {
        var element = toElement(target);
        if (!element) {
            return;
        }

        cacheButtonState(element);

        var loadingText = text;
        if (!loadingText && element.dataset.loadingText) {
            loadingText = element.dataset.loadingText;
        }
        if (!loadingText) {
            loadingText = 'Loading...';
        }

        if (element.tagName === 'BUTTON' || element.tagName === 'INPUT') {
            element.value = loadingText;
        } else {
            element.innerHTML = loadingText;
        }

        element.dataset.buttonState = 'loading';
        element.disabled = true;
        element.classList.add('is-loading');
    }

    function resetButton(target) {
        var element = toElement(target);
        if (!element) {
            return;
        }

        if (element.tagName === 'BUTTON' || element.tagName === 'INPUT') {
            if (element.dataset.buttonOriginalValue !== undefined) {
                element.value = element.dataset.buttonOriginalValue;
            }
        } else if (element.dataset.buttonOriginalHtml !== undefined) {
            element.innerHTML = element.dataset.buttonOriginalHtml;
        }

        element.dataset.buttonState = '';
        element.disabled = false;
        element.classList.remove('is-loading');
    }

    function initPopover(selector, options) {
        var targets = selector ? document.querySelectorAll(selector) : document.querySelectorAll('[data-bs-toggle="popover"]');
        targets.forEach(function (element) {
            var instance = bootstrap.Popover.getInstance(element);
            if (instance) {
                instance.dispose();
            }
            bootstrap.Popover.getOrCreateInstance(element, options);
        });
    }

    function initTooltip(selector, options) {
        var targets = selector ? document.querySelectorAll(selector) : document.querySelectorAll('[data-bs-toggle="tooltip"]');
        targets.forEach(function (element) {
            var instance = bootstrap.Tooltip.getInstance(element);
            if (instance) {
                instance.dispose();
            }
            bootstrap.Tooltip.getOrCreateInstance(element, options);
        });
    }

    function showTab(target) {
        var element = toElement(target);
        if (!element) {
            return;
        }
        bootstrap.Tab.getOrCreateInstance(element).show();
    }

    window.bsModal = {
        show: showModal,
        hide: hideModal,
        get: function (target) {
            var element = toElement(target);
            return element ? bootstrap.Modal.getInstance(element) : null;
        }
    };

    window.bsButton = {
        setLoading: setButtonLoading,
        reset: resetButton
    };

    window.bsPopover = {
        init: initPopover
    };

    window.bsTooltip = {
        init: initTooltip
    };

    window.bsTab = {
        show: showTab
    };

})(window, document, window.bootstrap, window.jQuery);
