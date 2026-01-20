(function (window, $) {
    'use strict';

    if (!$ || !window.bootstrap) {
        return;
    }

    var ATTRIBUTE_MAPPINGS = {
        toggle: 'toggle',
        target: 'target',
        dismiss: 'dismiss',
        parent: 'parent',
        ride: 'ride',
        slide: 'slide',
        slideTo: 'slide-to',
        spy: 'spy',
        offset: 'offset',
        animation: 'animation',
        container: 'container',
        placement: 'placement',
        trigger: 'trigger',
        title: 'title',
        content: 'content',
        html: 'html',
        boundary: 'boundary',
        fallbackPlacement: 'fallback-placement',
        customClass: 'custom-class',
        originalTitle: 'original-title'
    };

    function remapDataAttributes() {
        Object.keys(ATTRIBUTE_MAPPINGS).forEach(function (legacyKey) {
            var newSuffix = ATTRIBUTE_MAPPINGS[legacyKey];
            var legacyAttr = 'data-' + legacyKey;
            var modernAttr = 'data-bs-' + newSuffix;
            var elements = document.querySelectorAll('[' + legacyAttr + ']');

            Array.prototype.forEach.call(elements, function (element) {
                if (!element.hasAttribute(modernAttr)) {
                    element.setAttribute(modernAttr, element.getAttribute(legacyAttr));
                }
            });
        });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', remapDataAttributes);
    } else {
        remapDataAttributes();
    }

    var buttonDataKey = 'bs.button';
    var originalButton = $.fn.button;

    function cacheOriginalState($element) {
        if ($element.data(buttonDataKey + '.originalHtml') === undefined) {
            $element.data(buttonDataKey + '.originalHtml', $element.html());
        }
        if ($element.data(buttonDataKey + '.originalText') === undefined) {
            $element.data(buttonDataKey + '.originalText', $element.text());
        }
        if ($element.is('input, button')) {
            if ($element.data(buttonDataKey + '.originalValue') === undefined) {
                $element.data(buttonDataKey + '.originalValue', $element.val());
            }
        }
    }

    function applyButtonState($element, text) {
        cacheOriginalState($element);

        if ($element.is('input, button')) {
            $element.val(text);
        } else {
            $element.html(text);
        }

        $element.prop('disabled', true).addClass('disabled is-loading');
    }

    function resetButtonState($element) {
        var originalHtml = $element.data(buttonDataKey + '.originalHtml');
        var originalValue = $element.data(buttonDataKey + '.originalValue');

        if (originalValue !== undefined && $element.is('input, button')) {
            $element.val(originalValue);
        } else if (originalHtml !== undefined) {
            $element.html(originalHtml);
        }

        $element.prop('disabled', false).removeClass('disabled is-loading');
    }

    if (typeof originalButton === 'function') {
        $.fn.button = function (config) {
            if (typeof config === 'string' && config !== 'toggle' && config !== 'dispose') {
                return this.each(function () {
                    var $element = $(this);

                    if (config === 'reset') {
                        resetButtonState($element);
                        return;
                    }

                    var stateText = config;
                    if (config === 'loading') {
                        stateText = $element.data('loading-text') || 'Loading...';
                    }

                    applyButtonState($element, stateText);
                });
            }

            return originalButton.apply(this, arguments);
        };

        $.fn.button.Constructor = originalButton.Constructor || window.bootstrap.Button;
    }

})(window, window.jQuery);
