(function () {
  function getErrorContainer(el) {
    var id = el.getAttribute('data-error-target');
    var container = id ? document.getElementById(id) : null;
    if (!container) {
      var next = el.nextElementSibling;
      if (next && next.classList.contains('invalid-feedback')) {
        container = next;
      } else {
        container = document.createElement('div');
        container.className = 'invalid-feedback d-none';
        container.setAttribute('aria-live', 'polite');
        el.parentNode.insertBefore(container, el.nextSibling);
      }
    }
    return container;
  }

  function showError(el, message) {
    var container = getErrorContainer(el);
    el.setAttribute('aria-invalid', 'true');
    el.classList.add('is-invalid');
    container.textContent = message || '此欄位不符合要求';
    container.classList.remove('d-none');
  }

  function clearError(el) {
    var container = getErrorContainer(el);
    el.removeAttribute('aria-invalid');
    el.classList.remove('is-invalid');
    if (container) {
      container.textContent = '';
      container.classList.add('d-none');
    }
  }

  function validateElement(el) {
    var value = (el.value || '').trim();
    var max = el.getAttribute('maxlength');
    var pattern = el.getAttribute('pattern');

    // Skip disabled or hidden elements
    if (el.disabled) return true;
    var style = window.getComputedStyle(el);
    if (style.display === 'none' || style.visibility === 'hidden') return true;

    // Required
    if (el.hasAttribute('required') && value.length === 0) {
      showError(el, '此欄位為必填');
      return false;
    }

    // Maxlength (if present)
    if (max) {
      var maxNum = parseInt(max, 10);
      if (!isNaN(maxNum) && value.length > maxNum) {
        showError(el, '請輸入不超過 ' + maxNum + ' 個字');
        return false;
      }
    }

    // Pattern (if present)
    if (pattern && value.length > 0) {
      // HTML pattern 預設為整體比對，這裡亦使用全字元比對
      var re;
      try {
        re = new RegExp('^(' + pattern + ')$');
      } catch (e) {
        // 無效正則，略過
        re = null;
      }
      if (re && !re.test(value)) {
        showError(el, '格式不符合要求');
        return false;
      }
    }

    // Built-in validity fallback
    if (typeof el.checkValidity === 'function' && !el.checkValidity()) {
      // 使用瀏覽器預設訊息或通用訊息
      showError(el, el.validationMessage || '此欄位不符合要求');
      return false;
    }

    // Passed
    clearError(el);
    return true;
  }

  function initForm(form) {
    // Trim on submit & validate
    form.addEventListener('submit', function (e) {
      var elements = form.querySelectorAll('input, textarea, select');
      var firstInvalid = null;
      elements.forEach(function (el) {
        if (typeof el.value === 'string') el.value = el.value.trim();
      });
      for (var i = 0; i < elements.length; i++) {
        var el = elements[i];
        var ok = validateElement(el);
        if (!ok && !firstInvalid) firstInvalid = el;
      }
      if (firstInvalid) {
        e.preventDefault();
        firstInvalid.focus();
      }
    });

    // Live update
    form.addEventListener('input', function (e) {
      var el = e.target;
      if (!el || !form.contains(el)) return;
      validateElement(el);
    });
  }

  function init() {
    // Opt-in by attribute to避免影響既有表單
    var forms = document.querySelectorAll('form[data-validate="lite"]');
    for (var i = 0; i < forms.length; i++) {
      initForm(forms[i]);
    }
  }

  // Expose for manual use
  window.FormValidatorLite = {
    initForm: initForm,
    validateElement: validateElement,
    init: init
  };

  // Auto init after DOM ready
  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', init);
  } else {
    init();
  }
})();
