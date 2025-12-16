
/*
    Functions on Main page
*/
var isTabClosing = false;

function TabCloseClicked(s, e) {
    //var index = s.name;
    //index = index.substr(index.indexOf('TTC') + 3);
    //index = index.substr(0, index.indexOf('_'));
    //ReportTabPages.SetActiveTabIndex(index);
    var cssClass = $('table#' + s.name).parent().parents('td').attr("class");
    if (cssClass.toLowerCase().indexOf("dxtcactivetab") >= 0) {
        var id = ReportTabPages.GetActiveTab().name;
        $('#' + id).remove();
        isTabClosing = false;
    }
    else {
        isTabClosing = true;
    }
}

function ReportTabPageTabChanged(s, e) {
    var id = ReportTabPages.GetActiveTab().name;
    if (isTabClosing) {
        isTabClosing = false;
        // Remove tab page
        $('#' + id).remove();

        TabClose.DoClick();
    }
    else {
        // Not click on close button
        // Change to another page
        SelectTabPage(id);
    }
}

function GenerateTabPage() {
    // Delay a bit to wait for rendering controls
    //setTimeout("ContentTemplateInit();", 2000);
    showContentLoading("body");
    ContentTemplateInit();
}

function SelectTabPage(id) {
    $('.page-container').hide();
    $('#' + id).show();
    hideContentLoading();
}

function ContentTemplateInit() {
    var html = ContentTemplate.GetContentHtml();
    ContentTemplate.SetContentHtml("");
    var control = $(html);
    if ($('#content-box #' + control.attr("id"))) {
        $('#content-box #' + control.attr("id")).remove();
    }
    $('#content-box').append(html);
    $('.page-container').hide();
    $('#' + control.attr("id")).show();
}

function showPopup(title, url, width, height, closeFunction) {
    var popup = null;
    if (typeof MainPopup !== "undefined") {
        popup = MainPopup;
    }
    else if (typeof parent.MainPopup !== "undefined") {
        popup = parent.MainPopup;
    }

    if (popup !== null) {
        popup.SetHeaderText(title);
        popup.SetContentHtml("");
        popup.SetContentUrl(url);

        if (width !== null && width !== undefined) {
            popup.SetWidth(width);
        }
        if (height !== null && height !== undefined) {
            popup.SetHeight(height);
        }

        popup.Show();

        if (typeof closeFunction == "function") {
            popup.CloseUp.ClearHandlers();
            popup.CloseUp.AddHandler(function (s, e) {
                closeFunction();
            });
        }
    }
    else {
        console.log("MainPopup is not defined");
    }
}

function showPopupWithHtml(title, html, width, height, closeFunction) {
    var popup = null;
    if (typeof MainPopup !== "undefined") {
        popup = MainPopup;
    }
    else if (typeof parent.MainPopup !== "undefined") {
        popup = parent.MainPopup;
    }

    if (popup !== null) {
        popup.SetHeaderText(title);
        popup.SetContentHtml(html);

        if (width !== null && width !== undefined) {
            popup.SetWidth(width);
        }
        if (height !== null && height !== undefined) {
            popup.SetHeight(height);
        }

        popup.Show();

        if (typeof closeFunction == "function") {
            popup.CloseUp.ClearHandlers();
            popup.CloseUp.AddHandler(function (s, e) {
                closeFunction();
            });
        }
    }
    else {
        console.log("MainPopup is not defined");
    }
}

function closePopup() {
    if (typeof MainPopup !== "undefined") {
        MainPopup.Hide();
    }
    else if (typeof parent.MainPopup !== "undefined") {
        parent.MainPopup.Hide();
    }
}

function showContentLoading(id) {
    var loadingPanel = null;
    if (typeof ContentLoadingPanel !== "undefined") {
        loadingPanel = ContentLoadingPanel;
    }
    else if (typeof parent.ContentLoadingPanel !== "undefined") {
        loadingPanel = parent.ContentLoadingPanel;
    }

    if (loadingPanel !== null) {
        if (id === null || id === undefined || id === "") {
            loadingPanel.ShowInElementByID('body');
        }
        else {
            loadingPanel.ShowInElementByID(id);
        }
    }
    else {
        console.log("ContentLoadingPanel is not defined");
    }
}

function hideContentLoading() {
    if (typeof ContentLoadingPanel !== "undefined") {
        ContentLoadingPanel.Hide();
    }
    if (typeof parent.ContentLoadingPanel !== "undefined") {
        parent.ContentLoadingPanel.Hide();
    }
}

function findObject(parent, name) {
    return parent[name];
    //for (var obj in parent) {
    //    if (obj === name) {
    //        return obj;
    //    }
    //}

    //return null;
}

function showConfiguration(w, callback) {
    if (w === undefined || w === null) {
        w = "100%";
    }
    else {
        if (typeof w == "number" || w.indexOf('%') < 0) {
            w = w + "px";
        }
    }

    $('.report-panel .overlay').fadeIn(1000);
    $('.report-panel').animate({
        'margin-right': w
    }, 1000);
    $('.configuration-panel').animate({
        width: w
    }, 1000, function () {
        $('.configuration-panel').removeClass("minimize");
        $('.report-panel .overlay').width($('.report-panel').width());
        $('.report-panel .overlay').height($('.report-panel').height());
        if (typeof SavedInformation !== "undefined") {
            SavedInformation.Set("IsEditing", true);
        }
        if (typeof CancelEditing !== "undefined") {
            CancelEditing.SetVisible(true);
        }

        if (callback != null && callback != undefined && typeof callback == "function") {
            callback();
        }
    });
}

function hideConfiguration() {
    $('.overlay').animate({
        opacity: 'hide',
        width: $('.report-panel').parent().width() + "px"
    }, 1000);
    $('.report-panel').animate({
        'margin-right': "0px"
    }, 1000);
    $('.configuration-panel').animate({
        width: '0px'
    }, 1000, function () {
        $('.configuration-panel').removeClass("maximize");
        $('.configuration-panel').addClass("minimize");
        if (typeof SavedInformation !== "undefined") {
            SavedInformation.Remove("IsEditing");
        }
        if (typeof CancelEditing !== "undefined") {
            CancelEditing.SetVisible(false);
        }
    });
}

function showErrorMessage(text) {
    $('.error-box').text(text);
    $('.error-box').show();
    $('.error-box').effect('bounce', {}, 300);
}

function showSuccessMessage(text) {
    $('.success-box').text(text);
    $('.success-box').show();
    $('.success-box').effect('bounce', {}, 300);
}

function initTooltips(selector) {
    if (typeof TooltipController !== "undefined") {
        if (selector === undefined || selector === null) {
            selector = "[tooltip]";
        }
        $(selector).each(function () {
            $(this).hover(
                function () {
                    // Show tooltip
                    if ($(this).attr("tooltip") !== undefined && $(this).attr("tooltip") !== null) {
                        TooltipController.SetContentHtml($(this).attr("tooltip"));
                        TooltipController.ShowAtPos($(this).offset().left + $(this).width(), $(this).offset().top + $(this).height());
                    }
                },
                function () {
                    TooltipController.Hide();
                });
        });
    }
}