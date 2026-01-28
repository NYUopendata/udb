(function(){
  if (!window.jQuery) return;
  var $ = window.jQuery;

  function applyDefaults(){
    try {
      if ($.fn && $.fn.selectpicker) {
        // Set plugin-level defaults
        if ($.fn.selectpicker.Constructor && $.fn.selectpicker.Constructor.DEFAULTS) {
          $.fn.selectpicker.Constructor.DEFAULTS.selectAllText = "全選";
          $.fn.selectpicker.Constructor.DEFAULTS.deselectAllText = "取消全選";
          $.fn.selectpicker.Constructor.DEFAULTS.noneResultsText = "找不到符合項目";
        }
        if ($.fn.selectpicker.defaults) {
          $.fn.selectpicker.defaults.selectAllText = "全選";
          $.fn.selectpicker.defaults.deselectAllText = "取消全選";
          $.fn.selectpicker.defaults.noneResultsText = "找不到符合項目";
        }

        // When any selectpicker is loaded/refreshed/shown, enforce zh-TW labels on actions buttons
        $(document)
          .off('loaded.bs.select rendered.bs.select refreshed.bs.select shown.bs.select', 'select.selectpicker')
          .on('loaded.bs.select rendered.bs.select refreshed.bs.select shown.bs.select', 'select.selectpicker', function(){
            var $container = $(this).parent();
            var $actions = $container.find('.bs-actionsbox');
            if ($actions.length) {
              $actions.find('.bs-select-all').text('全選');
              $actions.find('.bs-deselect-all').text('取消全選');
            }
          });
      }
    } catch (e) {
      // swallow
    }
  }

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', applyDefaults);
  } else {
    applyDefaults();
  }
})();
