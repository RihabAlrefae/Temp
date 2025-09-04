function selectStage(buttonStep) {
    var targetStage = buttonStep.parentElement.getAttribute("stage-target");

    const elementsWithStageTarget = document.querySelectorAll('[stage-target]');

    // Log the elements
    elementsWithStageTarget.forEach((element) => {
        element.setAttribute("class", "step");
    });

    buttonStep.parentElement.setAttribute("class", "step active");


    const activeStep = document.querySelector('.dstepper-block');

    activeStep.setAttribute("class", "content");

    document.getElementById(targetStage.replace('#', '')).setAttribute("class", "content active dstepper-block");


}