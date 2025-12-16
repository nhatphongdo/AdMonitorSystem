function showleftmenu(order) {
    if (order == 1) {
        $("#leftmenu1").addClass("selectleftmenu");
        $("#leftmenu2").remove();
        $("#leftmenu3").remove();
        $("#leftmenu4").remove();
        $("#leftmenu5").remove();
        $("#leftmenu6").remove();
    } else if (order == 2) {
        $("#leftmenu2").addClass("selectleftmenu");
        $("#leftmenu1").remove();
        $("#leftmenu3").remove();
        $("#leftmenu4").remove();
        $("#leftmenu5").remove();
        $("#leftmenu6").remove();
    } else if (order == 3) {
        $("#leftmenu3").addClass("selectleftmenu");
        $("#leftmenu1").remove();
        $("#leftmenu2").remove();
        $("#leftmenu4").remove();
        $("#leftmenu5").remove();
        $("#leftmenu6").remove();
    } else if (order == 4) {
        $("#leftmenu4").addClass("selectleftmenu");
        $("#leftmenu1").remove();
        $("#leftmenu2").remove();
        $("#leftmenu3").remove();
        $("#leftmenu5").remove();
        $("#leftmenu6").remove();
    } else if (order == 5) {
        $("#leftmenu5").addClass("selectleftmenu");
        $("#leftmenu1").remove();
        $("#leftmenu2").remove();
        $("#leftmenu3").remove();
        $("#leftmenu4").remove();
        $("#leftmenu6").remove();

    } else if (order == 6) {
        $("#leftmenu6").addClass("selectleftmenu");
        $("#leftmenu1").remove();
        $("#leftmenu2").remove();
        $("#leftmenu3").remove();
        $("#leftmenu4").remove();
        $("#leftmenu5").remove();
    }
}


function updatePosition(objselect, bannerID, resultID) {
    $("#load").show();
    var value = objselect.options[objselect.selectedIndex].value;
    if (value != "") {
        $.ajax({
            type: 'POST',
            url: '/ManageCampaign/ajaxupdatePosition.aspx',
            data: 'id=' + bannerID + '&ps=' + value,
            success: function (html) {
                if (html == "positionerr") {
                    alert("Position này không tồn tại!");
                } else if (html == "none") {
                    alert("Banner này không tồn tại!");
                } else {
                    $("#" + resultID).html(html);
                }
                $("#load").hide();
            }
        });
    }
}

function ShowToolTip() {

    $("#PlanReport tr td").mouseover(function () {
        if ($(this).html() != "") {
            $(this).children.css("display", "block");
            $(this).mouseout(function () {
                $(this).children.css("display", "none");
            });
        }
    });

}
function ShowThis(obj) {
    if ($(obj).html() != "") {
        $(obj).find(".tooltip").each(function () {
            $(this).css("display", "block");
        });
    }
}
function HideThis(obj) {
    if ($(obj).html() != "") {
        $(obj).find(".tooltip").each(function () {
            $(this).css("display", "none");
        });
    }
}

function ShowThisCamp(obj) {
    if ($(obj).html() != "") {
        $(obj).find(".tooltipCampaign").each(function () {
            $(this).css("display", "block");
        });
    }
}
function HideThisCamp(obj) {
    if ($(obj).html() != "") {
        $(obj).find(".tooltipCampaign").each(function () {
            $(this).css("display", "none");
        });
    }
}


function ResetCheck(parentID, thisobj) {
    if ($(thisobj).attr("checked")) {
        $("#" + parentID).attr("checked", true);
    }

}
function UnCheck(classItem, parentID, thisobj) {

    if ($(thisobj).attr("checked")) {
        $("." + classItem + " input:checkbox").each(function () {
            $(this).attr('checked', true);
            SetCampaign("ListCampaignID", this);
            if (parentID != "") {
                $(this).bind("change", function () {
                    ResetCheck(parentID, this);
                });
            }
        });
    } else {
        $("." + classItem + " input:checkbox").each(function () {
            $(this).attr('checked', false);
            SetCampaign("ListCampaignID", this);
            if (parentID == "") {
                $(this).bind("change", function () {
                    ResetCheck($(thisobj).attr("id"), this);
                });
            }
        });
    }
}

function SetCampaign(itemID, thisobj) {
    if ($(thisobj).attr("id").length > 3) {
        if ($(thisobj).attr("id").substring(0, 3) == "cam") {
            var id = "";
            if ($(thisobj).val() != undefined || $(thisobj).val() != "") {
                id += $(thisobj).val();
            }
            var strValue = $("#" + itemID).val();

            if ($(thisobj).attr("checked")) {

                if (strValue == "" || strValue == undefined) {
                    $("#" + itemID).val(id);
                } else {
                    $("#" + itemID).val(strValue + ";" + id);
                }
            } else {
                var arr = strValue.split(";");
                var newValue = "";
                for (i = 0; i < arr.length; ++i) {
                    if (arr[i] != id) {
                        newValue += arr[i] + ";";
                    }
                }
                if (newValue.length > 0) {
                    newValue = newValue.substr(0, newValue.length - 1);
                }
                $("#" + itemID).val(newValue);
            }
        }
    }
    SetBrand("ListBrandID", thisobj);

}

function SetAdv(itemID, thisobj) {

    if ($(thisobj).attr("class") == "advertisercb") {
        var id = "";
        if ($(thisobj).val() != undefined || $(thisobj).val() != "") {
            id += $(thisobj).val();
        }
        var strValue = $("#" + itemID).val();
        if ($(thisobj).attr("checked")) {
            if (strValue == "" || strValue == undefined) {
                $("#" + itemID).val(id);
            } else {
                $("#" + itemID).val(strValue + ";" + id);
            }
        } else {
            var arr = strValue.split(";");
            var newValue = "";
            for (i = 0; i < arr.length; ++i) {
                if (arr[i] != id) {
                    newValue += arr[i] + ";";
                }
            }
            if (newValue.length > 0) {
                newValue = newValue.substr(0, newValue.length - 1);
            }
            $("#" + itemID).val(newValue);
        }
    }
}

function SetBrand(itemID, thisobj) {
    if ($(thisobj).attr("id").length > 2) {
        if ($(thisobj).attr("id").substring(0, 2) == "cb") {
            var id = "";
            if ($(thisobj).val() != undefined || $(thisobj).val() != "") {
                id += $(thisobj).val();
            }
            var strValue = $("#" + itemID).val();
            if ($(thisobj).attr("checked")) {
                if (strValue == "" || strValue == undefined) {
                    $("#" + itemID).val(id);
                } else {
                    $("#" + itemID).val(strValue + ";" + id);
                }
            } else {
                var arr = strValue.split(";");
                var newValue = "";
                for (i = 0; i < arr.length; ++i) {
                    if (arr[i] != id) {
                        newValue += arr[i] + ";";
                    }
                }
                if (newValue.length > 0) {
                    newValue = newValue.substr(0, newValue.length - 1);
                }
                $("#" + itemID).val(newValue);
            }
        }
    }
}

function SetSite(itemID, thisobj) {

    var strValue = "";
    $(".cbsite").each(function () {
        var arrSite = strValue.split(';');
        if ($(this).attr("checked")) {
            if (!CheckInArray($(this).val(), arrSite)) {
                strValue += $(this).val() + ";";
            }
        }
    });
    if (strValue.length > 0 && strValue.lastIndexOf(';') == strValue.length - 1) {
        strValue = strValue.substring(0, strValue.lastIndexOf(';'));
    }
    $("#" + itemID).val(strValue);

}

function CheckInArray(value, arr) {
    for (var i = 0; i < arr.length; ++i) {
        if (value == arr[i])
            return true;
    }
    return false;
}

function BindCheckBox(cbID, resultID, value) {
    $("#" + cbID).trigger("click");

}