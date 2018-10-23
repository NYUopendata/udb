
/// <reference path="c1.mvc.core.lib.d.ts" />

/*
    * Copyright(c) GrapeCity, Inc.  All rights reserved.
    */
/**
* Defines a series of classes, interfaces and functions related to the viewer controls.
*/
declare module wijmo.viewer {
    /** Defines the view modes. */
    enum ViewMode {
        /** The single view mode. */
        Single = 0,
        /** The continuouse view mode. */
        Continuous = 1,
    }
    /**
     * Defines an abstract class for the viewer controls.
     */
    class ViewerBase extends Control {
        private _scrollbarWidth;
        private _leftPanel;
        _viewContainer: HTMLElement;
        private _viewWrapper;
        private _initialTop;
        private _initialLeft;
        private _isScrolling;
        private _pageNumberChangedByScrolling;
        private _reportContainer;
        private _preFetchPageCount;
        _pages: any[];
        _documentEventKey: string;
        private _keepSerConnTimer;
        private _documentSource;
        private _pageNumber;
        private _zoomFactor;
        private _viewMode;
        private _serviceUrl;
        private _filePath;
        private _needBind;
        _sidePanel: HTMLElement;
        _toolbar: HTMLElement;
        private _splitter;
        private _viewPane;
        private _pageSetupDialog;
        private static _bookmarkAttr;
        private static _isIE;
        private static _bookmarkReg;
        private static _defaultZoomValues;
        /**
         * Gets or sets the template used to instantiate the Viewer controls.
         */
        static controlTemplate: string;
        _documentSourceChanged: Event;
        /**
         * Occurs after the page number is changed.
         */
        pageNumberChanged: Event;
        /**
         * Occurs after the view mode is changed.
         */
        viewModeChanged: Event;
        /**
         * Occurs after the zoom factor is changed.
         */
        zoomFactorChanged: Event;
        /**
         * Initializes a new instance of a @see:ViewerBase control.
         *
         * @param element The DOM element that will host the control, or a selector for the host element (e.g. '#theCtrl').
         * @param options JavaScript object containing initialization data for the control.
         */
        constructor(element: any, options?: any);
        /**
         * Gets or sets the service url.
         */
        serviceUrl: string;
        /**
         * Gets or sets the document path.
         */
        filePath: string;
        /**
         * Refreshes the control.
         *
         * @param fullUpdate Whether to update the control layout as well as the content.
         */
        refresh(fullUpdate?: boolean): void;
        _getSource(): _DocumentSource;
        _needBindDocumentSource(): void;
        private _init(options?);
        private _bindEvents();
        _goToBookmark(name: string): void;
        private _onViewScrolling();
        private _createChildren();
        private _initSplitter();
        _toggleSplitter(collapsed?: boolean): void;
        private _resetViewContainerWidth();
        private _initSidePanel();
        private _highlightPosition(pageIndex, boundsList);
        private _scrollToPosition(position);
        private _initSidePanelSearch();
        private _initSidePanelOutlines();
        private _initSidePanelThumbnails();
        private _scrollToCurrentPage();
        private _scrollToInitialPosition();
        private _initToolbar();
        private _initToolbarZoom();
        private _initToolbarPageSettings();
        private _initToolbarViewMode();
        private _initToolbarPageNavigation();
        private _onExportClicked(menu);
        private _initToolbarExport();
        /**
         * Shows the page setup dialog.
         */
        showPageSetupDialog(): void;
        private _createPageSetupDialog();
        /**
         * Stretches page to show the whole page in viewer.
         */
        zoomToView(): void;
        /**
         * Stretches page to fit the width of viewer.
         */
        zoomToViewWidth(): void;
        private _getScrollbarWidth();
        private _getViewPortHeight();
        private _getViewPortWidth();
        private _setPageLandscape(landscape);
        private _setPageSettings(pageSettings);
        _reRenderDocument(): void;
        private _zoomBtnClicked(zoomIn, zoomValues);
        _getDocumentSource(): _DocumentSource;
        _setDocumentSource(value: _DocumentSource): void;
        _loadDocument(value: _DocumentSource): IPromise;
        private _onDocumentSourceLoadCompleted();
        private _renderSinglePage(viewPage, pageNumber);
        private _replaceBookmarkLink(svg);
        private _changePageZoom(viewPage);
        private _renderContinuousPage();
        _clearKeepSerConnTimer(): void;
        _keepServiceConnection(): void;
        _getExpiredTime(): number;
        _disposeDocument(): void;
        _resetDocument(): void;
        private _addContinuousPage();
        private _addSinglePage();
        /**
         * Moves to the page at the specified index.
         *
         * @param index Index of the page to move to.
         * @return An @see:wijmo.viewer.IPromise object.
         */
        moveToPage(index: number): IPromise;
        _setPageNumber(value: number): IPromise;
        _updatePageNumber(value: number): void;
        /**
         * Gets or sets the zoom factor.
         */
        zoomFactor: number;
        private _changeViewerZoom();
        /** Gets or sets the view mode. */
        viewMode: ViewMode;
        private _updateViewPage();
        /**
         * Raises the @see:_documentSourceChanged event.
         *
         * @param e The event arguments.
         */
        _onDocumentSourceChanged(e?: EventArgs): void;
        /**
         * Raises the @see:pageNumberChanged event.
         *
         * @param e The event arguments.
         */
        onPageNumberChanged(e?: EventArgs): void;
        /**
         * Raises the @see:viewModeChanged event.
         *
         * @param e The event arguments.
         */
        onViewModeChanged(e?: EventArgs): void;
        /**
         * Raises the @see:zoomFactorChanged event.
         *
         * @param e The event arguments.
         */
        onZoomFactorChanged(e?: EventArgs): void;
    }
    class _SideTabs extends Control {
        private _headersContainer;
        private _contentsContainer;
        private _idCounter;
        private _tabPages;
        private _tabPageDic;
        tabPageActived: Event;
        expanded: Event;
        collapsed: Event;
        static _hiddenCss: string;
        static _activedCss: string;
        static _collapsedCss: string;
        static controlTemplate: string;
        constructor(element: any);
        applyTemplate(css: string, tpl: string, parts: Object): HTMLElement;
        tabPages: _TabPage[];
        getTabPage(id: string): _TabPage;
        getFirstShownTabPage(except?: _TabPage): _TabPage;
        activedTabPage: _TabPage;
        removePage(page: string | _TabPage): void;
        addPage(title: string, svgIcon: string, index?: number): _TabPage;
        isCollapsed: boolean;
        hide(page: string | _TabPage): void;
        show(page: string | _TabPage): void;
        deactive(page: string | _TabPage): void;
        active(page: string | _TabPage): void;
        onTabPageActived(): void;
        onExpanded(): void;
        onCollapsed(): void;
        collapse(): void;
        expand(): void;
        _getNewTabPageId(): string;
    }
    class _TabPage {
        private _header;
        private _outContent;
        private _content;
        private _id;
        constructor(outContent: HTMLElement, header: HTMLElement, id: string);
        isActived: boolean;
        isHidden: boolean;
        id: string;
        header: HTMLElement;
        content: HTMLElement;
        outContent: HTMLElement;
        format(customizer: (_TabPage: this) => void): void;
    }
    class _Toolbar extends Control {
        constructor(element: any);
        addSeparator(): HTMLElement;
        addCustomItem(element: any): void;
        addSvgButton(title: string, svgContent: string, command?: Function): HTMLElement;
    }
    function _createSvgBtn(svgContent: string): HTMLElement;
    class _PageSetupDialog extends wijmo.input.Popup {
        private _btnClose;
        private _btnCancel;
        private _btnApply;
        private _divPaperKind;
        private _divOrientation;
        private _divMarginsLeft;
        private _divMarginsTop;
        private _divMarginsRight;
        private _divMarginsBottom;
        private _cmbPaperKind;
        private _cmbOrientation;
        private _numMarginsLeft;
        private _numMarginsTop;
        private _numMarginsRight;
        private _numMarginsBottom;
        private _uiUpdating;
        applied: Event;
        pageSettings: _IPageSettings;
        static controlTemplate: string;
        constructor(ele: any);
        private _addEvents();
        private _apply();
        private _updateValue();
        private onApplied();
        onShowing(e: CancelEventArgs): boolean;
        _updateUI(): void;
        onShown(e?: EventArgs): void;
        showWithValue(pageSettings: _IPageSettings): void;
    }
    function _setLandscape(pageSettings: _IPageSettings, landscape: boolean): void;
    function _clonePageSettings(src: _IPageSettings): _IPageSettings;
    function _enumToArray(enumType: any): _IEnumItem[];
    function _removeChildren(node: HTMLElement, condition?: (ele: Element) => boolean): void;
    interface _IEnumItem {
        text: string;
        value: number;
    }
    function _toDOMs(html: string): DocumentFragment;
    function _toDOM(html: string): HTMLElement;
    function _addEvent(elm: any, evType: string, fn: Function, useCapture?: boolean): void;
    function _checkImageButton(button: HTMLElement, checked: boolean): void;
    function _disableImageButton(button: HTMLElement, disabled: boolean): void;
    function _isDisabledImageButton(button: HTMLElement): boolean;
    function _isCheckedImageButton(button: HTMLElement): boolean;
    function _addWjHandler(key: string, event: Event, func: IEventHandler, self?: any): void;
    function _removeAllWjHandlers(key: string, event: Event): void;
}

declare module wijmo.viewer {
    /**
     * Defines a base and abstract class for the report viewer controls.
     */
    class ReportViewerBase extends ViewerBase {
        /**
         * Initializes a new instance of a @see:ReportViewerBase control.
         *
         * @param element The DOM element that will host the control, or a selector for the host element (e.g. '#theCtrl').
         * @param options JavaScript object containing initialization data for the control.
         */
        constructor(element: any, options?: any);
        private static _isRequiringParameters(parameters);
        private _initSidePanelParameters();
        private _updateLoadingDivContent(content);
        _getExpiredTime(): number;
        _innerDocumentSource: _ReportBase;
        _loadDocument(value: _ReportBase): IPromise;
        _reRenderDocument(): void;
        _onDocumentStatusChanged(): void;
        private _renderDocumentSource();
        _getStatusUtilCompleted(): void;
        _disposeDocument(): void;
        _getSource(): _ReportBase;
    }
    class _ParametersEditor extends Control {
        private _itemSources;
        private _parameters;
        private _errors;
        private static _paramIdAttr;
        private static _errorsHiddenCss;
        private _errorsVisible;
        private _validateTimer;
        private _lastEditedParam;
        commit: Event;
        validate: Event;
        constructor(element: any);
        _setErrors(value: any[]): void;
        parameters: Object;
        itemsSource: _IParameter[];
        _setErrorsVisible(value: boolean): void;
        _updateErrorsVisible(): void;
        onCommit(): void;
        onValidate(): void;
        _deferValidate(paramName: string, beforeValidate?: Function, afterValidate?: Function): void;
        private _updateErrorDiv();
        _render(): void;
        _validateParameters(): boolean;
        static _isFloat(value: string): boolean;
        static _checkValueType(value: string, isSpecificType: Function): boolean;
        private _generateComboEditor(parameter);
        private _updateParameters(parameter, value);
        private _generateBoolEditor(parameter);
        private _generateStringEditor(parameter);
        private _createTextarea(value, dataType);
        private _bindTextChangedEvent(element, parameter);
        private _generateNumberEditor(parameter);
        private _generateDateTimeEditor(parameter);
        private _validateNullValueOfParameter(element);
    }
    class _MultiSelectEx {
        private _itemsSource;
        private _selectAllItem;
        private _multiSelect;
        private _selectedAll;
        private _innerCheckedItemsChanged;
        checkedItemsChanged: Event;
        constructor(element: HTMLElement);
        _updateHeader(): string;
        onIsDroppedDownChanged(): void;
        onCheckedItemsChanged(sender: any, e: any): void;
        isEditable: boolean;
        isDisabled: boolean;
        displayMemberPath: string;
        selectedValuePath: string;
        itemsSource: any[];
        checkedItems: any[];
        _updateSelectedAll(): void;
    }
}

declare module wijmo.viewer {
    /**
     * Defines the report viewer control for displaying a FlexReport document source.
     */
    class ReportViewer extends ReportViewerBase {
        private _reportName;
        /**
         * Initializes a new instance of a @see:ReportViewer control.
         *
         * @param element The DOM element that will host the control, or a selector for the host element (e.g. '#theCtrl').
         * @param options JavaScript object containing initialization data for the control.
         */
        constructor(element: any, options?: any);
        /**
         * Gets or sets the report name.
         */
        reportName: string;
        _getSource(): _FlexReport;
        /**
         * Gets the report names defined in the specified report file.
         *
         * @param serviceUrl The root url of service.
         * @param reportFilePath The report file path.
         * @return An @see:wijmo.viewer.IPromise object with a string array which contians the report names.
         */
        static getReportNames(serviceUrl: string, reportFilePath: string): IPromise;
    }
}

declare module wijmo.viewer {
    /**
     * Defines an abstract document source class.
     */
    class _DocumentSource {
        private _hasOutlines;
        private _pageCount;
        private _service;
        private _supportedExportProviders;
        private _pageSettings;
        private _isLoadCompleted;
        private _isDisposed;
        private _errors;
        /**
         * Occurs after the page count changes.
         */
        pageCountChanged: Event;
        /**
         * Occurs after the document is disposed.
         */
        disposed: Event;
        /**
         * Occurs when the pageSettings property value changes.
         */
        pageSettingsChanged: Event;
        /**
         * Occurs when the document is loaded completed.
         */
        loadCompleted: Event;
        /**
         * Creates the document source.
         *
         * @param options The document service information.
         */
        constructor(options: _IDocumentService);
        _updateIsLoadCompleted(value: boolean): void;
        _updateIsDisposed(value: boolean): void;
        _checkHasOutlines(responseData: any): boolean;
        _checkIsLoadCompleted(responseData: any): boolean;
        _checkIsDisposed(responseData: any): boolean;
        /** Gets the errors of this document. */
        errors: string[];
        /** Gets a boolean value indicates if this document is loaded completed. */
        isLoadCompleted: boolean;
        /** Gets a boolean value indicates if this document is disposed. */
        isDisposed: boolean;
        /** Gets the page settings. */
        pageSettings: _IPageSettings;
        /**
         * Raises the @see:pageSettingsChanged event.
         *
         * @param e The event arguments.
         */
        onPageSettingsChanged(e?: EventArgs): void;
        /**
         * Raises the @see:loadCompleted event.
         *
         * @param e The event arguments.
         */
        onLoadCompleted(e?: EventArgs): void;
        /**
         * Raises the @see:disposed event.
         *
         * @param e The event arguments.
         */
        onDisposed(e?: EventArgs): void;
        /**
         * Set the page settings.
         *
         * @param pageSettings page settings for the report.
         * @return An @see:IPromise object with @see:_IPageSettings.
         */
        setPageSettings(pageSettings: _IPageSettings): IPromise;
        _updatePageSettings(newValue: _IPageSettings): void;
        _innerService: _DocumentService;
        /**
         * Gets the array of @see:_IExportProvider of current document source.
         */
        supportedExportProviders: _IExportProvider[];
        /** Gets a boolean value indicats whether current document has outlines or not. */
        hasOutlines: boolean;
        /** Gets the page count of the document. */
        pageCount: number;
        /** Gets the service information of the document source.*/
        service: _IDocumentService;
        /**
         * Gets the bookmark by bookmark's name.
         *
         * @param name Name of the bookmark to look for.
         * @return An @see:IPromise object with @see:_IDocumentPosition.
         */
        getBookmark(name: string): IPromise;
        /**
         * Gets an array of outline of current document source.
         *
         * @return An @see:IPromise object with an @see:_IOutlineNode array.
         */
        getOutlines(): IPromise;
        /**
         * Disposes the current document source instance from service.
         *
         * @return An @see:IPromise object with information of document.
         */
        dispose(): IPromise;
        /**
         * Loads the current document source from service.
         *
         * @return An @see:IPromise object with information of document.
         */
        load(): IPromise;
        _update(data: any): void;
        _getPageCount(data: any): number;
        _updatePageCount(value: number): void;
        /**
         * Gets the document status.
         */
        getDocumentStatus(): IPromise;
        _createDocumentService(options: _IDocumentService): _DocumentService;
        /**
         * Raises the @see:pageCountChanged event.
         *
         * @param e @see:EventArgs that contains the event data.
         */
        onPageCountChanged(e?: EventArgs): void;
        /**
         * Prints the current report.
         */
        print(): void;
        /**
         * Renders the report into an export filter object.
         *
         * @param options Options of the export.
         * @return An @see:IPromise object with XMLHttpRequest.
         */
        renderToFilter(options: Object): IPromise;
        /**
         * Gets the file url of rendering the report into an export filter object.
         *
         * @param options Options of the export.
         * @return The file url of rendering the report into an export filter object.
         */
        getRenderToFilterUrl(options: Object): string;
        /**
         * Gets an array of Search by search options.
         *
         * @param text The text to match.
         * @param matchCase Whether to ignore case during the match.
         * @param wholeWord Whether to match the whole word, or just match the text.
         * @return An @see:IPromise object with an @see:_ISearchResult array.
         */
        search(text: string, matchCase?: boolean, wholeWord?: boolean): IPromise;
    }
    /**
     * Defines the settings of page.
     */
    interface _IPageSettings {
        /**
         * Height of page.
         */
        height: _Unit;
        /**
         * Width of page.
         */
        width: _Unit;
        /** Gets or sets the bottom margin. */
        bottomMargin: _Unit;
        /**
         * Gets or sets a value indicating whether to use landscape orientation.
         * Changing this property swaps height and width of the page.
         */
        landscape: boolean;
        /** Gets or sets the left margin. */
        leftMargin: _Unit;
        /** Gets or sets the paper kind. */
        paperSize: _PaperKind;
        /** Gets or sets the right margin. */
        rightMargin: _Unit;
        /** Gets or sets the top margin. */
        topMargin: _Unit;
    }
    /**
     * Describing the result of search.
     */
    interface _ISearchResult {
        /**
         * The adjacent text of this @see:_ISearchResult.
         */
        nearText: string;
        /**
         * The position of the search text in @see:nearText of this @see:_ISearchResult.
         */
        positionInNearText: number;
        /**
         * The bounds list of this @see:_ISearchResult.
         */
        boundsList: _IRect[];
        /**
         * The page index of this @see:_ISearchResult.
         */
        pageIndex: number;
    }
    /**
     * Used during report rendering to build tree of outlines.
     */
    interface _IOutlineNode {
        /**
         * The caption of this @see:_IOutlineNode.
         */
        caption: string;
        /**
         * The children array of @see:IOutline of this @see:_IOutlineNode.
         */
        children: _IOutlineNode[];
        /**
         * The level of this @see:IOutline.
         */
        level: number;
        /**
         * The @see:_IDocumentPosition of this @see:_IOutlineNode.
         */
        position: _IDocumentPosition;
    }
    /**
    * Describing a set of four floating-point numbers that represent the location and size of a rectangle.
    */
    interface _IRect {
        /**
         * The x-coordinate of the upper-left corner of this @see:_IRect.
         */
        x: number;
        /**
         * The y-coordinate of the upper-left corner of this @see:_IRect.
         */
        y: number;
        /**
         * The width of this @see:_IRect.
         */
        width: number;
        /**
         * The height of this @see:_IRect.
         */
        height: number;
    }
    /**
     * Describing the information of position of page.
     */
    interface _IDocumentPosition {
        /**
         * The bound of this @see:_IDocumentPosition.
         */
        pageBounds: _IRect;
        /**
         * The page index of this @see:_IDocumentPosition.
         */
        pageIndex: number;
    }
    /**
     * Describing a supported export format.
     */
    interface _IExportProvider {
        /**
         * Short description of the current export format.
         */
        name: string;
        /**
         * Default filename extension for the current export format.
         */
        format: string;
        /**
         * The array of @see:_IExportOptionsDescription for the current export format.
         */
        optionsDescription?: _IExportOptionsDescription[];
    }
    /**
     * Describing options of export format.
     */
    interface _IExportOptionsDescription {
        /**
         * Name of the @see:_IExportOptionsDescription.
         */
        name: string;
        /**
         * Data type of the @see:_IExportOptionsDescription.
         */
        type: string;
        /**
         * Default value of the @see:_IExportOptionsDescription.
         */
        defaultValue: string;
        /**
         * Supported values of the @see:_IExportOptionsDescription.
         */
        allowedValues?: string[];
    }
    /** Defines the document service. */
    interface _IDocumentService {
        /** The service url. */
        serviceUrl: string;
        /** The document path. */
        filePath: string;
    }
    class _DocumentService implements _IDocumentService {
        private _url;
        private _documentPath;
        constructor(options: _IDocumentService);
        serviceUrl: string;
        filePath: string;
        getDocumentStatus(): IPromise;
        setPageSettings(pageSettings: _IPageSettings): IPromise;
        getBookmark(name: string): IPromise;
        load(): IPromise;
        dispose(): IPromise;
        getOutlines(): IPromise;
        renderToFilter(options: Object): IPromise;
        search(text: string, matchCase?: boolean, wholeWord?: boolean): IPromise;
        getRenderToFilterUrl(options: Object): string;
    }
    function _pageSettingsJsonReviver(k: string, v: any): any;
    function _strEndsWith(text: string, suffix: string): boolean;
    function _appendQueryString(url: string, queries: Object): string;
    function _joinUrl(...data: (string | string[])[]): string;
    function _joinStringUrl(data: string[]): string[];
    function _prepareStringUrl(data: string): string[];
    function _httpRequest(url: string, settings?: _IHttpRequest): XMLHttpRequest;
    function _objToParams(obj: Object): string;
    interface _IHttpRequest {
        method?: string;
        data?: any;
        async?: boolean;
        cache?: boolean;
        success?: (xhr: XMLHttpRequest) => void;
        user?: string;
        password?: string;
        requestHeaders?: any;
        beforeSend?: (xhr: XMLHttpRequest) => void;
        error?: (xhr: XMLHttpRequest) => void;
        complete?: (xhr: XMLHttpRequest) => void;
    }
    function _disableCache(url: string): string;
    function _twipToPixel(value: number): number;
    /**
     * Enumerates units of measurement.
     */
    enum _UnitType {
        /** Specifies the document unit (1/300 inch) as the unit of measure. */
        Document = 0,
        /** Specifies the inch as the unit of measure. */
        Inch = 1,
        /** Specifies the millimeter as the unit of measure. */
        Mm = 2,
        /** Specifies the pica unit (1/6 inch) as the unit of measure. */
        Pica = 3,
        /** Specifies a printer's point (1/72 inch) as the unit of measure. */
        Point = 4,
        /** Specifies a twip (1/1440 inch) as the unit of measure. */
        Twip = 5,
        /** Specifies a hundredths of an inch as the unit of measure. */
        InHs = 6,
        /** Specifies 1/75 inch as the unit of measure. */
        Display = 7,
        /** Specifies centimetre's as the unit of measure. */
        Cm = 8,
        /** Specifies DIP's 1/96 inch as the unit of measure. */
        Dip = 9,
    }
    /** A utility structure specifying some values related to units of measurement. */
    class _Unit {
        /** Millimeters per inch. */
        static _MmPerInch: number;
        /** Document units per inch. */
        static _DocumentUnitsPerInch: number;
        /** Points per inch. */
        static _PointsPerInch: number;
        /** Twips per inch. */
        static _TwipsPerInch: number;
        /** Picas per inch. */
        static _PicaPerInch: number;
        /** Centimeters per inch. */
        static _CmPerInch: number;
        /** Display units per inch. */
        static _DisplayPerInch: number;
        /** DIP units per inch. */
        static _DipPerInch: number;
        private static _unitTypes;
        private static _unitTypeDic;
        private _value;
        private _units;
        private _valueInPixel;
        /**
         * Creates a _Unit instance.
         * @param value The value.
         * @param units The units of the value. If it is not passed, it is Dip for default.
         */
        constructor(value: any, units?: _UnitType);
        private static _initUnitTypeDic();
        /** Gets the value of the current unit. */
        value: number;
        /** Gets the unit of measurement of the current unit. */
        units: _UnitType;
        /** Gets the value in pixel. */
        valueInPixel: number;
        /**
         * Convert to string.
         *
         * @return The string of converting result.
         */
        toString(): string;
        /**
         * Convert the unit to string.
         *
         * @param unit The unit used to convert.
         * @return The string of converting result.
         */
        static toString(unit: _Unit): string;
        /**
         * Convert the value from one kind of unit to another.
         *
         * @param value The value used to convert.
         * @param from The units of the value.
         * @param to The units which is converted to.
         * @return The number of converting result.
         */
        static convertValue(value: number, from: _UnitType, to: _UnitType): number;
    }
    /**
     * Defines the interface of promise which is used for asynchronous calling.
     */
    interface IPromise {
        /**
         * Call the function after the promise is fulfilled or rejected.
         *
         * @param onFulfilled The function which will be executed when the promise is fulfilled.
         * This has a single parameter, the fulfillment value. If returns a value, it will be
         * passed to next callback function. If no return values, the origin value will be passed to next.
         * @param onRejected The function which will be executed when the promise is rejected.
         * This has a single parameter, the rejection reason. If returns a value, it will be
         * passed to next callback function. If no return values, the origin value will be passed to next.
         * @return An IPromise equivalent to the value you return from onFulfilled/onRejected after being passed.
         */
        then(onFulfilled?: (value?: any) => any, onRejected?: (reason?: any) => any): IPromise;
        /**
         * Call the function after the promise is rejected.
         *
         * @param onRejected The function which will be executed when the promise is rejected.
         * This has a single parameter, the rejection reason. The return value will be
         * passed to next callback function.
         * @return An IPromise equivalent to the value you return from onFulfilled/onRejected after being passed.
         */
        catch(onRejected: (reason?: any) => any): IPromise;
    }
    class _Promise implements IPromise {
        private _callbacks;
        then(onFulfilled?: (value?: any) => any, onRejected?: (reason?: any) => any): IPromise;
        catch(onRejected: (reason?: any) => any): IPromise;
        resolve(value?: any): void;
        reject(reason?: any): void;
        onFulfilled(value: any): void;
        onRejected(reason: any): void;
    }
    class _CompositedPromise extends _Promise {
        private _promises;
        constructor(promises: IPromise[]);
        _init(): void;
    }
    /**
     * Specifies the standard paper sizes.
     */
    enum _PaperKind {
        /**  The paper size is defined by the user.*/
        Custom = 0,
        /** Letter paper (8.5 in. by 11 in.).*/
        Letter = 1,
        /** Letter small paper (8.5 in. by 11 in.).*/
        LetterSmall = 2,
        /** Tabloid paper (11 in. by 17 in.).*/
        Tabloid = 3,
        /** Ledger paper (17 in. by 11 in.).*/
        Ledger = 4,
        /** Legal paper (8.5 in. by 14 in.).*/
        Legal = 5,
        /** Statement paper (5.5 in. by 8.5 in.).*/
        Statement = 6,
        /** Executive paper (7.25 in. by 10.5 in.).*/
        Executive = 7,
        /** A3 paper (297 mm by 420 mm).*/
        A3 = 8,
        /** A4 paper (210 mm by 297 mm).*/
        A4 = 9,
        /** A4 small paper (210 mm by 297 mm).*/
        A4Small = 10,
        /** A5 paper (148 mm by 210 mm).*/
        A5 = 11,
        /** B4 paper (250 mm by 353 mm).*/
        B4 = 12,
        /** B5 paper (176 mm by 250 mm).*/
        B5 = 13,
        /** Folio paper (8.5 in. by 13 in.).*/
        Folio = 14,
        /**  Quarto paper (215 mm by 275 mm).*/
        Quarto = 15,
        /** Standard paper (10 in. by 14 in.).*/
        Standard10x14 = 16,
        /** Standard paper (11 in. by 17 in.).*/
        Standard11x17 = 17,
        /** Note paper (8.5 in. by 11 in.).*/
        Note = 18,
        /**  #9 envelope (3.875 in. by 8.875 in.).*/
        Number9Envelope = 19,
        /** #10 envelope (4.125 in. by 9.5 in.).*/
        Number10Envelope = 20,
        /** #11 envelope (4.5 in. by 10.375 in.).*/
        Number11Envelope = 21,
        /** #12 envelope (4.75 in. by 11 in.).*/
        Number12Envelope = 22,
        /** #14 envelope (5 in. by 11.5 in.).*/
        Number14Envelope = 23,
        /** C paper (17 in. by 22 in.).*/
        CSheet = 24,
        /** D paper (22 in. by 34 in.).*/
        DSheet = 25,
        /** E paper (34 in. by 44 in.).*/
        ESheet = 26,
        /** DL envelope (110 mm by 220 mm).*/
        DLEnvelope = 27,
        /**  C5 envelope (162 mm by 229 mm).*/
        C5Envelope = 28,
        /** C3 envelope (324 mm by 458 mm). */
        C3Envelope = 29,
        /** C4 envelope (229 mm by 324 mm). */
        C4Envelope = 30,
        /** C6 envelope (114 mm by 162 mm). */
        C6Envelope = 31,
        /** C65 envelope (114 mm by 229 mm). */
        C65Envelope = 32,
        /** B4 envelope (250 mm by 353 mm). */
        B4Envelope = 33,
        /** B5 envelope (176 mm by 250 mm). */
        B5Envelope = 34,
        /**  B6 envelope (176 mm by 125 mm). */
        B6Envelope = 35,
        /** Italy envelope (110 mm by 230 mm). */
        ItalyEnvelope = 36,
        /** Monarch envelope (3.875 in. by 7.5 in.). */
        MonarchEnvelope = 37,
        /** 6 3/4 envelope (3.625 in. by 6.5 in.). */
        PersonalEnvelope = 38,
        /** US standard fanfold (14.875 in. by 11 in.). */
        USStandardFanfold = 39,
        /** German standard fanfold (8.5 in. by 12 in.). */
        GermanStandardFanfold = 40,
        /** German legal fanfold (8.5 in. by 13 in.). */
        GermanLegalFanfold = 41,
        /** ISO B4 (250 mm by 353 mm). */
        IsoB4 = 42,
        /** Japanese postcard (100 mm by 148 mm). */
        JapanesePostcard = 43,
        /** Standard paper (9 in. by 11 in.). */
        Standard9x11 = 44,
        /** Standard paper (10 in. by 11 in.). */
        Standard10x11 = 45,
        /** Standard paper (15 in. by 11 in.). */
        Standard15x11 = 46,
        /** Invitation envelope (220 mm by 220 mm). */
        InviteEnvelope = 47,
        /** Letter extra paper (9.275 in. by 12 in.). This value is specific to the PostScript
          *  driver and is used only by Linotronic printers in order to conserve paper. */
        LetterExtra = 50,
        /** Legal extra paper (9.275 in. by 15 in.). This value is specific to the PostScript
          *  driver and is used only by Linotronic printers in order to conserve paper. */
        LegalExtra = 51,
        /** Tabloid extra paper (11.69 in. by 18 in.). This value is specific to the
         *   PostScript driver and is used only by Linotronic printers in order to conserve
         *   paper. */
        TabloidExtra = 52,
        /** A4 extra paper (236 mm by 322 mm). This value is specific to the PostScript
         *    driver and is used only by Linotronic printers to help save paper. */
        A4Extra = 53,
        /** Letter transverse paper (8.275 in. by 11 in.). */
        LetterTransverse = 54,
        /** A4 transverse paper (210 mm by 297 mm). */
        A4Transverse = 55,
        /** Letter extra transverse paper (9.275 in. by 12 in.). */
        LetterExtraTransverse = 56,
        /** SuperA/SuperA/A4 paper (227 mm by 356 mm). */
        APlus = 57,
        /** SuperB/SuperB/A3 paper (305 mm by 487 mm). */
        BPlus = 58,
        /** Letter plus paper (8.5 in. by 12.69 in.). */
        LetterPlus = 59,
        /** A4 plus paper (210 mm by 330 mm). */
        A4Plus = 60,
        /** A5 transverse paper (148 mm by 210 mm). */
        A5Transverse = 61,
        /** JIS B5 transverse paper (182 mm by 257 mm). */
        B5Transverse = 62,
        /** A3 extra paper (322 mm by 445 mm). */
        A3Extra = 63,
        /** A5 extra paper (174 mm by 235 mm). */
        A5Extra = 64,
        /** ISO B5 extra paper (201 mm by 276 mm). */
        B5Extra = 65,
        /** A2 paper (420 mm by 594 mm). */
        A2 = 66,
        /** A3 transverse paper (297 mm by 420 mm). */
        A3Transverse = 67,
        /** A3 extra transverse paper (322 mm by 445 mm). */
        A3ExtraTransverse = 68,
        /** Japanese double postcard (200 mm by 148 mm). Requires Windows 98, Windows
         *    NT 4.0, or later. */
        JapaneseDoublePostcard = 69,
        /** A6 paper (105 mm by 148 mm). Requires Windows 98, Windows NT 4.0, or later. */
        A6 = 70,
        /** Japanese Kaku #2 envelope. Requires Windows 98, Windows NT 4.0, or later. */
        JapaneseEnvelopeKakuNumber2 = 71,
        /** Japanese Kaku #3 envelope. Requires Windows 98, Windows NT 4.0, or later. */
        JapaneseEnvelopeKakuNumber3 = 72,
        /** Japanese Chou #3 envelope. Requires Windows 98, Windows NT 4.0, or later. */
        JapaneseEnvelopeChouNumber3 = 73,
        /** Japanese Chou #4 envelope. Requires Windows 98, Windows NT 4.0, or later. */
        JapaneseEnvelopeChouNumber4 = 74,
        /** Letter rotated paper (11 in. by 8.5 in.). */
        LetterRotated = 75,
        /** A3 rotated paper (420 mm by 297 mm). */
        A3Rotated = 76,
        /**  A4 rotated paper (297 mm by 210 mm). Requires Windows 98, Windows NT 4.0,
         *   or later. */
        A4Rotated = 77,
        /** A5 rotated paper (210 mm by 148 mm). Requires Windows 98, Windows NT 4.0,
         *   or later. */
        A5Rotated = 78,
        /** JIS B4 rotated paper (364 mm by 257 mm). Requires Windows 98, Windows NT
         *   4.0, or later. */
        B4JisRotated = 79,
        /** JIS B5 rotated paper (257 mm by 182 mm). Requires Windows 98, Windows NT
         *   4.0, or later. */
        B5JisRotated = 80,
        /** Japanese rotated postcard (148 mm by 100 mm). Requires Windows 98, Windows
         *   NT 4.0, or later.*/
        JapanesePostcardRotated = 81,
        /** Japanese rotated double postcard (148 mm by 200 mm). Requires Windows 98,
         *  Windows NT 4.0, or later.*/
        JapaneseDoublePostcardRotated = 82,
        /** A6 rotated paper (148 mm by 105 mm). Requires Windows 98, Windows NT 4.0,
         *   or later.*/
        A6Rotated = 83,
        /** Japanese rotated Kaku #2 envelope. Requires Windows 98, Windows NT 4.0, or
         *   later.*/
        JapaneseEnvelopeKakuNumber2Rotated = 84,
        /** Japanese rotated Kaku #3 envelope. Requires Windows 98, Windows NT 4.0, or
         *   later.*/
        JapaneseEnvelopeKakuNumber3Rotated = 85,
        /** Japanese rotated Chou #3 envelope. Requires Windows 98, Windows NT 4.0, or
         *   later.*/
        JapaneseEnvelopeChouNumber3Rotated = 86,
        /** Japanese rotated Chou #4 envelope. Requires Windows 98, Windows NT 4.0, or
         *   later.*/
        JapaneseEnvelopeChouNumber4Rotated = 87,
        /** JIS B6 paper (128 mm by 182 mm). Requires Windows 98, Windows NT 4.0, or
         *   later.*/
        B6Jis = 88,
        /** JIS B6 rotated paper (182 mm by 128 mm). Requires Windows 98, Windows NT
         *   4.0, or later.*/
        B6JisRotated = 89,
        /** Standard paper (12 in. by 11 in.). Requires Windows 98, Windows NT 4.0, or
         *   later.*/
        Standard12x11 = 90,
        /** Japanese You #4 envelope. Requires Windows 98, Windows NT 4.0, or later.*/
        JapaneseEnvelopeYouNumber4 = 91,
        /** Japanese You #4 rotated envelope. Requires Windows 98, Windows NT 4.0, or
         *   later.*/
        JapaneseEnvelopeYouNumber4Rotated = 92,
        /** People's Republic of China 16K paper (146 mm by 215 mm). Requires Windows
            98, Windows NT 4.0, or later.*/
        Prc16K = 93,
        /** People's Republic of China 32K paper (97 mm by 151 mm). Requires Windows
            98, Windows NT 4.0, or later.*/
        Prc32K = 94,
        /** People's Republic of China 32K big paper (97 mm by 151 mm). Requires Windows
         *   98, Windows NT 4.0, or later.*/
        Prc32KBig = 95,
        /** People's Republic of China #1 envelope (102 mm by 165 mm). Requires Windows
         *   98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber1 = 96,
        /** People's Republic of China #2 envelope (102 mm by 176 mm). Requires Windows
            98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber2 = 97,
        /** People's Republic of China #3 envelope (125 mm by 176 mm). Requires Windows
         *   98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber3 = 98,
        /** People's Republic of China #4 envelope (110 mm by 208 mm). Requires Windows
         *   98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber4 = 99,
        /** People's Republic of China #5 envelope (110 mm by 220 mm). Requires Windows
            98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber5 = 100,
        /** People's Republic of China #6 envelope (120 mm by 230 mm). Requires Windows
         *   98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber6 = 101,
        /** People's Republic of China #7 envelope (160 mm by 230 mm). Requires Windows
         *   98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber7 = 102,
        /** People's Republic of China #8 envelope (120 mm by 309 mm). Requires Windows
         *   98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber8 = 103,
        /** People's Republic of China #9 envelope (229 mm by 324 mm). Requires Windows
         *   98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber9 = 104,
        /** People's Republic of China #10 envelope (324 mm by 458 mm). Requires Windows
         *   98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber10 = 105,
        /** People's Republic of China 16K rotated paper (146 mm by 215 mm). Requires
         *   Windows 98, Windows NT 4.0, or later.*/
        Prc16KRotated = 106,
        /** People's Republic of China 32K rotated paper (97 mm by 151 mm). Requires
         *   Windows 98, Windows NT 4.0, or later.*/
        Prc32KRotated = 107,
        /** People's Republic of China 32K big rotated paper (97 mm by 151 mm). Requires
         *   Windows 98, Windows NT 4.0, or later.*/
        Prc32KBigRotated = 108,
        /**  People's Republic of China #1 rotated envelope (165 mm by 102 mm). Requires
         *    Windows 98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber1Rotated = 109,
        /** People's Republic of China #2 rotated envelope (176 mm by 102 mm). Requires
         *  Windows 98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber2Rotated = 110,
        /** People's Republic of China #3 rotated envelope (176 mm by 125 mm). Requires
         *   Windows 98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber3Rotated = 111,
        /** People's Republic of China #4 rotated envelope (208 mm by 110 mm). Requires
         *   Windows 98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber4Rotated = 112,
        /** People's Republic of China Envelope #5 rotated envelope (220 mm by 110 mm).
         *   Requires Windows 98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber5Rotated = 113,
        /** People's Republic of China #6 rotated envelope (230 mm by 120 mm). Requires
         *   Windows 98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber6Rotated = 114,
        /** People's Republic of China #7 rotated envelope (230 mm by 160 mm). Requires
            Windows 98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber7Rotated = 115,
        /** People's Republic of China #8 rotated envelope (309 mm by 120 mm). Requires
         *   Windows 98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber8Rotated = 116,
        /** People's Republic of China #9 rotated envelope (324 mm by 229 mm). Requires
         *   Windows 98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber9Rotated = 117,
        /** People's Republic of China #10 rotated envelope (458 mm by 324 mm). Requires
         *   Windows 98, Windows NT 4.0, or later.*/
        PrcEnvelopeNumber10Rotated = 118,
    }
}

declare module wijmo.viewer {
    /**
     * Defines an abstract report class.
     */
    class _ReportBase extends _DocumentSource {
        private _hasParameters;
        private _parameters;
        private _expiredDateTime;
        private _executionDateTime;
        private _status;
        /**
        * Occurs when the status property value changes.
        */
        statusChanged: Event;
        /** The execution date time of the running report. */
        executionDateTime: Date;
        /** Gets a boolean value indicates whether current report has parameters. */
        hasParameters: boolean;
        /** Gets the status of current report. */
        status: _ExecutionStatus;
        /** The expired date time of the cache. */
        expiredDateTime: Date;
        /**
         * Loads the current document source from service.
         *
         * @return An @see:wijmo.viewer.IPromise object with @see:_IExecutionInfo.
         */
        load(): IPromise;
        _getPageCount(data: _IExecutionInfo): number;
        _checkHasOutlines(data: _IExecutionInfo): boolean;
        _updateStatus(newValue: _ExecutionStatus): void;
        /**
         * Stops the rendering of current document source.
         *
         * @return An @see:wijmo.viewer.IPromise object with @see:_IExecutionInfo.
         */
        cancel(): IPromise;
        /**
         * Raises the @see:statusChanged event.
         *
         * @param e The event arguments.
         */
        onStatusChanged(e?: EventArgs): void;
        /**
         * Gets the status of cached report in server.
         *
         * @return An @see:wijmo.viewer.IPromise object with @see:_IExecutionInfo.
         */
        getDocumentStatus(): IPromise;
        /**
         * Remove the current document source from service.
         *
         * @return An @see:wijmo.viewer.IPromise object with @see:_IExecutionInfo.
         */
        dispose(): IPromise;
        /**
         * Set the parameters.
         *
         * @param parameters Parameters for the report.
         * @return An @see:wijmo.viewer.IPromise object with an @see:_IParameter array.
         */
        setParameters(parameters: Object): IPromise;
        /**
         * Gets an array of parameter of current document source.
         *
         * @return An @see:wijmo.viewer.IPromise object with an @see:_IParameter array.
         */
        getParameters(): IPromise;
        _update(data: _IExecutionInfo): void;
        _checkIsLoadCompleted(data: _IExecutionInfo): boolean;
        _checkIsDisposed(data: _IExecutionInfo): boolean;
        _createDocumentService(options: _IDocumentService): _ReportService;
        _innerService: _ReportService;
        /**
         * Render the report.
         *
         * @return An @see:wijmo.viewer.IPromise object with @see:_IExecutionInfo.
         */
        render(): IPromise;
    }
    class _ReportService extends _DocumentService {
        cancel(): IPromise;
        dispose(): IPromise;
        load(): IPromise;
        render(): IPromise;
        setParameters(parameters: Object): IPromise;
        getParameters(): IPromise;
        getDocumentStatus(): IPromise;
    }
    function _parseExecutionInfo(json: string): _IExecutionInfo;
    function _executionInfoJsonReviver(k: string, v: any): any;
    /** The execution information. */
    interface _IExecutionInfo {
        /** The report id. */
        reportId: string;
        /** The report cache id. */
        cacheId: string;
        /** The execution status. */
        status: _ExecutionStatus;
        /** The error list. */
        errorList: string[];
        /** The progress of the execution. */
        progress: number;
        /** The completed page count. */
        completedPageCount: number;
        /** A boolean value indicates if the report has parameters.*/
        hasParameters: boolean;
        /** A boolean value indicates if the report has outlines.*/
        hasOutlines: boolean;
        /** The expired date time of the cache. */
        expiredDateTime: Date;
        /** The execution date time of the running report. */
        executionDateTime: Date;
        /** The page settings of the report. */
        pageSettings: _IPageSettings;
    }
    /**
     * Describes the status of the Execution.
     */
    enum _ExecutionStatus {
        /**
         * The report is Loaded.
         */
        Loaded = 0,
        /**
         * The report is rendering.
         */
        Rendering = 1,
        /**
         * The report is rendered.
         */
        Completed = 2,
        /**
         * The report rendering is stopped.
         */
        Stopped = 3,
        /**
         * The report is cleared.
         */
        Cleared = 4,
        /**
         * The execution is not found.
         */
        NotFound = 5,
    }
    /**
     * Describing a user-defined parameter.
     */
    interface _IParameter {
        /**
         * Name of the @see:_IParameter.
         */
        name: string;
        /**
         * Data type of the @see:_IParameter.
         */
        dataType: _ParameterType;
        /**
         * Indicating the value for this @see:_IParameter can be Null.
         * Cannot be true if this is a multivalue parameter.
         */
        nullable: boolean;
        /**
         * Supported values of the @see:_IParameter.
         */
        allowedValues: any[];
        /**
         * Value of the @see:_IParameter. Value can be specifed as array if is a multivalue @see:_IParameter
         * in this case all items should have same type item can not be an array.
         */
        value: any;
        /**
         * Indicating the @see:_IParameter should not be displayed to the user.
         */
        hidden: boolean;
        /**
         * Indicating this is a multivalue @see:_IParameter.
         */
        multiValue: boolean;
        /**
         * Prompt to display when asking for @see:_IParameter values.
         */
        prompt: string;
        /** The error which occurs after the parameter is set. */
        error?: string;
    }
    /**
     * Specifies the type of a value.
     */
    enum _ParameterType {
        /**
         * Bool type.
         */
        Boolean = 0,
        /**
         * Date time type.
         */
        DateTime = 1,
        /**
         * Time type.
         */
        Time = 2,
        /**
         * Int type.
         */
        Integer = 3,
        /**
         * Float type.
         */
        Float = 4,
        /**
         * String type
         */
        String = 5,
    }
}

declare module wijmo.viewer {
    /**
     * Defines the _FlexReport class.
     */
    class _FlexReport extends _ReportBase {
        private static _supportedExportProviders;
        /**
         * Creates a _FlexReport instance.
         *
         * @param options The flex report service information.
         */
        constructor(options: _IFlexReportService);
        /** Gets the report name. */
        reportName: string;
        /**
         * Gets the array of @see:wijmo.viewer._IExportProvider of current DocumentSource.
         */
        supportedExportProviders: _IExportProvider[];
        _innerService: _FlexReportService;
        _createDocumentService(options: _IFlexReportService): _FlexReportService;
        /**
         * Gets the report names defined in the specified report file.
         *
         * @param serviceUrl The root url of service.
         * @param reportFilePath The report file path.
         * @return An @see:wijmo.viewer.IPromise object with a string array which contians the report names.
         */
        static getReportNames(serviceUrl: string, reportFilePath: string): IPromise;
    }
    interface _IFlexReportService extends _IDocumentService {
        /** The report name. */
        reportName: string;
    }
    class _FlexReportService extends _DocumentService implements _IFlexReportService {
        private _reportName;
        private static _apiPrefix;
        private static _renderAction;
        private static _loadAction;
        private static _searchAction;
        private static _cancelAction;
        private static _outlinesAction;
        private static _exportAction;
        private static _reportsController;
        private static _reportController;
        private static _reportCacheController;
        private static _parametersAction;
        private static _bookmarkAction;
        private static _pageSettingsAction;
        private _cacheId;
        private _status;
        private static _invalidReportControllerError;
        private static _invalidReportCacheControllerError;
        constructor(options: _IFlexReportService);
        static getReportNames(serviceUrl: string, reportFilePath: string): IPromise;
        reportName: string;
        getBookmark(name: string): IPromise;
        getDocumentStatus(): IPromise;
        _getReportCache(): IPromise;
        getParameters(): IPromise;
        _getReportUrl(...params: string[]): string;
        _getReportCacheUrl(...params: string[]): string;
        _checkReportController(promise: _Promise): boolean;
        _checkReportCacheController(promise?: _Promise): boolean;
        render(): IPromise;
        load(): IPromise;
        cancel(): IPromise;
        dispose(): IPromise;
        getOutlines(): IPromise;
        renderToFilter(options: Object): IPromise;
        getRenderToFilterUrl(options: Object): string;
        search(text: string, matchCase?: boolean, wholeWord?: boolean): IPromise;
        setPageSettings(pageSettings: _IPageSettings): IPromise;
        setParameters(parameters: Object): IPromise;
    }
}

