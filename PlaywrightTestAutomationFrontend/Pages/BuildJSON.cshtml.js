let checkElementOptions = [
    { id: 'Description', name: 'Description', required: false },
    { id: 'ElementSelector', name: 'Element Selector', required: false },
    { id: 'ElementLabel', name: 'Element Label', required: false },
    { id: 'Nth', name: 'Nth', required: false },
    { id: 'Timeout', name: 'Timeout', required: false },
    { id: 'IFrameName', name: 'IFrame Name', required: false },
]
let clickElementOptions = [
    { id: 'Description', name: 'Description', required: false },
    { id: 'ElementSelector', name: 'Element Selector', required: false },
    { id: 'ElementText', name: 'Element Text', required: false },
    { id: 'Nth', name: 'Nth', required: false },
    { id: 'SubElementSelector', name: 'Sub-Element Selector', required: false },
    { id: 'Timeout', name: 'Timeout', required: false },
    { id: 'IFrameName', name: 'IFrame Name', required: false },
]
let clickElementConditionalOptions = [
    { id: 'Description', name: 'Description', required: false },
    { id: 'ElementSelector', name: 'Element Selector', required: false },
    { id: 'ElementText', name: 'Element Text', required: false },
    { id: 'Nth', name: 'Nth', required: false },
    { id: 'SubElementSelector', name: 'Sub-Element Selector', required: false },
    { id: 'SkipText', name: 'Skip Text', required: true },
    { id: 'NonSkipText', name: 'Non-skip Text', required: true },
    { id: 'Timeout', name: 'Timeout', required: false },
    { id: 'IFrameName', name: 'IFrame Name', required: false },
]
let dropdownChooseOptions = [
    { id: 'Description', name: 'Description', required: false },
    { id: 'ElementSelector', name: 'Element Selector', required: false },
    { id: 'ElementText', name: 'Element Text', required: false },
    { id: 'Nth', name: 'Nth', required: false },
    { id: 'OptionSelector', name: 'Option Selector', required: false },
    { id: 'OptionText', name: 'Option Text', required: false },
    { id: 'Timeout', name: 'Timeout', required: false },
    { id: 'IFrameName', name: 'IFrame Name', required: false },
]
let fillElementOptions = [
    { id: 'Description', name: 'Description', required: false },
    { id: 'ElementSelector', name: 'Element Selector', required: false },
    { id: 'FillText', name: 'Fill Text', required: true },
    { id: 'Timeout', name: 'Timeout', required: false },
    { id: 'IFrameName', name: 'IFrame Name', required: false },
]
let gotoUrlOptions = [
    { id: 'Description', name: 'Description', required: false },
    { id: 'Url', name: 'URL', required: true },
    { id: 'Retries', name: 'Retries', required: false },
]
let keyboardTypeOptions = [
    { id: 'Description', name: 'Description', required: false },
    { id: 'TypedText', name: 'Typed Text', required: true },
]
let waitForTimeoutOptions = [
    { id: 'Description', name: 'Description', required: false },
    { id: 'Timeout', name: 'Timeout', required: true },
]
let waitForValueOptions = [
    { id: 'Description', name: 'Description', required: false },
    { id: 'ElementSelector', name: 'Element Selector', required: false },
    { id: 'Value', name: 'Value', required: true },
    { id: 'Timeout', name: 'Timeout', required: true },
    { id: 'IFrameName', name: 'IFrame Name', required: false },
]

let testJsonObj = {}
testJsonObj.testCollectionName = "Test Collection"
testJsonObj.browserName = "msedge"
testJsonObj.concurrentExecutions = 1
testJsonObj.steps = []
testJsonObj.data = []
testJsonObj.data[0] = {}
testJsonObj.data[0].testName = "first test"
testJsonObj.data[0].dataElements = {}

$(document).ready(function () {
    $('.testStep').hide();

    buildTestStepForm('CheckElement', checkElementOptions)
    buildTestStepForm('ClickElement', clickElementOptions)
    buildTestStepForm('ClickElementConditional', clickElementConditionalOptions)
    buildTestStepForm('ClickElementPopup', clickElementOptions)
    buildTestStepForm('DropdownChoose', dropdownChooseOptions)
    buildTestStepForm('FillElement', fillElementOptions)
    buildTestStepForm('GotoUrl', gotoUrlOptions)
    buildTestStepForm('KeyboardType', keyboardTypeOptions)
    buildTestStepForm('WaitForTimeout', waitForTimeoutOptions)
    buildTestStepForm('WaitForValue', waitForValueOptions)

    updateTestJsonObjText()

    $('#testStepTypeSelect').change(function () {
        $('.testStep').hide();

        let selectedValue = $(this).val()
        $('#' + selectedValue).show()
    });

    $('.stepForm').submit(function (event) {
        event.preventDefault()

        var formId = $(this).attr('id')

        generateJsonForTestStep(formId)
    });

    $('#dataForm').submit(function (event) {
        event.preventDefault()

        console.log("ping")

        let key = $('#dataKey').val()
        let val = $('#dataValue').val()
        $('#dataKey').val("")
        $('#dataValue').val("")

        testJsonObj.data[0].dataElements[key] = val

        updateTestJsonObjText()
    });

    $("#downloadBtn").click(function () {
        $("<a />", {
            "download": "data.json",
            "href": "data:application/json," + encodeURIComponent(JSON.stringify(testJsonObj, null, 2))
        }).appendTo("body")
            .click(function () {
                $(this).remove()
            })[0].click()
    });

    $('#applyEditsBtn').click(function () {
        let text = $('#testJsonObjText').text()
        testJsonObj = JSON.parse(text)
        updateTestJsonObjText()
    });
});

function buildTestStepForm(testStep, stepOptions) {
    var $stepForm = $('<form method=\'post\'>').attr({ id: testStep + 'Form', class: 'stepForm'})

    stepOptions.forEach(function (s) {
        var $div = $('<div class=\'formLine\'>')
        $div.appendTo($stepForm)

        let requiredAsterisk = s.required ? " *" : ""
        var $label = $('<label>').text(s.name + requiredAsterisk).attr({ for: s.id + 'Input' });
        $label.appendTo($div)

        var $input = $('<input type=\'text\'>').attr({ id: s.id + 'Input', type: 'text' })
        $input.appendTo($div)
    });    

    var $submitBtn = $('<button id=\'addBtn\' type=\'submit\'>').text('Add Test Step')
    $submitBtn.appendTo($stepForm)

    $('#' + testStep).append($stepForm)
}

function generateJsonForTestStep(formId) {
    var testStepObj = {
        action: $('#testStepTypeSelect').val()
    }

    $('input:visible').each(function () {
        let key = $(this).attr('id').replace('Input', '')
        let val = $(this).val()

        if (val !== "") {
            testStepObj[key] = val
        }

        $(this).val("")
    });

    testJsonObj.steps.push(testStepObj)

    updateTestJsonObjText()
}

function updateTestJsonObjText() {
    let printJson = JSON.stringify(testJsonObj, null, 2)
    $('#testJsonObjText').text(printJson)
}