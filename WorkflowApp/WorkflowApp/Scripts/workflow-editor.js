document.addEventListener('DOMContentLoaded', function () {
    const drawflowContainer = document.getElementById('drawflow');
    if (!drawflowContainer) {
        console.error('FATAL: Drawflow container #drawflow not found in the HTML!');
        return;
    }

    // --- Global Variables ---
    const workflowId = drawflowContainer.dataset.workflowId;
    const editor = new Drawflow(drawflowContainer);
    let workflowHub = null;

    // --- INITIALIZATION ---
    function initialize() {
        editor.start();
        registerDrawflowNodes();
        setupEventHandlers();
        setupDragAndDrop();
        connectToSignalR();
        loadWorkflowData();
    }

    function connectToSignalR() {
        console.log("Attempting to connect to SignalR hub...");
        workflowHub = $.connection.workflowHub;

        // Define the client-side method that the server's background worker will call
        workflowHub.client.notifyCaptureComplete = function (jobId, success, imageUrl, message) {
            console.log("9. SignalR notification received from worker:", { jobId, success, imageUrl, message });

            const nodeElement = document.querySelector(`[data-job-id='${jobId}']`);
            if (nodeElement) {
                if (success) {
                    updateNodeWithImage(nodeElement.id.replace('node-', ''), nodeElement, imageUrl);
                } else {
                    alert(`Frame capture failed for job ${jobId}: ${message}`);
                    console.error(`Frame capture failed for job ${jobId}:`, message);
                }

                // Reset the button and remove the job ID attribute
                const captureBtn = nodeElement.querySelector('button');
                if (captureBtn) {
                    captureBtn.innerHTML = 'Capture Now';
                    captureBtn.disabled = false;
                }
                nodeElement.removeAttribute('data-job-id');
            } else {
                console.warn(`Received SignalR notification for Job ID ${jobId}, but no corresponding node was found on the canvas.`);
            }
        };

        // Start the SignalR connection
        $.connection.hub.start().done(function () {
            console.log('SignalR connected successfully.');
        }).fail(function (err) {
            console.error('SignalR connection failed: ' + err);
            alert('Error: Real-time connection to the server could not be established.');
        });
    }

    function loadWorkflowData() {
        $.get('/Workflow/GetWorkflowData/' + workflowId)
            .done(function (response) {
                if (response && response.GraphData) {
                    try {
                        const savedData = JSON.parse(response.GraphData);
                        if (savedData && savedData.drawflow) {
                            editor.import(savedData);
                            console.log("Workflow data loaded successfully.");
                        }
                    } catch (e) {
                        console.error("Error parsing saved workflow data.", e);
                    }
                }
            })
            .fail(function () {
                console.error("Failed to load workflow data from the server.");
            });
    }

    // --- EVENT HANDLERS & CORE LOGIC ---
    function setupEventHandlers() {
        document.getElementById('btnSave').addEventListener('click', saveWorkflow);
        document.getElementById('btnExecute').addEventListener('click', executeWorkflow);
        // Add other handlers for clear, import, export...
    }

    function saveWorkflow() {
        const graphData = editor.export();
        $.post('/Workflow/SaveWorkflowData', {
            id: workflowId,
            graphData: JSON.stringify(graphData)
        }).done(function (response) {
            if (response.success) {
                alert('Workflow saved!');
            } else {
                alert('Error saving workflow: ' + response.message);
            }
        }).fail(function () {
            alert('Failed to save workflow. Check server connection.');
        });
    }

    function executeWorkflow() {
        console.log("1. 'Execute Workflow' button clicked. Starting process...");

        const allNodes = editor.drawflow.drawflow.Home.data;
        console.log("2. Analyzing graph data:", allNodes);

        let captureNodesFound = 0;

        // Find every 'capture-frame' node and check its connections.
        for (const nodeId in allNodes) {
            const node = allNodes[nodeId];

            if (node.name === 'capture-frame') {
                captureNodesFound++;
                console.log(`3. Found a 'capture-frame' node (ID: ${node.id}). Checking its inputs.`);

                if (node.inputs && node.inputs.input_1 && node.inputs.input_1.connections.length > 0) {
                    const connection = node.inputs.input_1.connections[0];
                    const rtspNode = allNodes[connection.node];

                    if (rtspNode && rtspNode.name === 'rtsp-input') {
                        console.log(`4. Found connected RTSP source (ID: ${rtspNode.id})`, rtspNode);
                        const rtspUrl = rtspNode.data.url;

                        if (rtspUrl) {
                            console.log(`5. Extracted RTSP URL: "${rtspUrl}". Triggering capture.`);
                            const nodeElement = document.getElementById('node-' + nodeId);
                            queueFrameCapture(rtspUrl, nodeElement);
                        } else {
                            console.error("ERROR: RTSP node is connected, but its URL is empty. Make sure a URL is entered in the node's input field.");
                        }
                    }
                } else {
                    console.warn(`WARNING: Capture node (ID: ${node.id}) has no input connection.`);
                    alert(`Capture node (ID: ${node.id}) is not connected to an input. Please connect it to an RTSP source.`);
                }
            }
        }

        if (captureNodesFound === 0) {
            console.error("ERROR: No 'capture-frame' nodes found in the workflow.");
            alert("No 'Capture Frame' nodes found. Please add one to the canvas.");
        }
    }

    function queueFrameCapture(streamUrl, nodeElement) {
        console.log(`6. Calling server to queue capture for URL: "${streamUrl}"`);

        const captureBtn = nodeElement.querySelector('button');
        if (captureBtn) {
            captureBtn.innerHTML = '<i class="glyphicon glyphicon-refresh spinning"></i> Queued...';
            captureBtn.disabled = true;
        }

        $.post('/Workflow/CaptureFrame', { streamUrl: streamUrl, workflowId: workflowId })
            .done(function (response) {
                console.log("7. Server responded successfully:", response);
                if (response.success) {
                    nodeElement.setAttribute('data-job-id', response.jobId);
                    console.log(`8. Job ${response.jobId} successfully queued. Waiting for SignalR notification.`);
                } else {
                    console.error("SERVER ERROR: The server responded but indicated failure.", response.message);
                    alert('Server Error: ' + response.message);
                    if (captureBtn) {
                        captureBtn.innerHTML = 'Capture Now';
                        captureBtn.disabled = false;
                    }
                }
            })
            .fail(function (jqXHR, textStatus, errorThrown) {
                console.error("FATAL: AJAX call to server failed.", { status: textStatus, error: errorThrown });
                alert('Fatal Error: Could not contact the server to start the capture.');
                if (captureBtn) {
                    captureBtn.innerHTML = 'Capture Now';
                    captureBtn.disabled = false;
                }
            });
    }

    function updateNodeWithImage(targetNodeId, nodeElement, imageUrl) {
        if (!nodeElement || !imageUrl) return;

        const imgContainer = nodeElement.querySelector('.captured-image');
        const imgElement = imgContainer ? imgContainer.querySelector('img') : null;
        if (imgElement) {
            // Add a timestamp to break browser cache
            imgElement.src = imageUrl + '?t=' + new Date().getTime();
            imgContainer.style.display = 'block';
        }
    }

    // --- NODE REGISTRATION & DRAG/DROP ---
    function registerDrawflowNodes() {
        // NOTE: Copy your specific HTML for each node here.
        editor.registerNode('rtsp-input', {
            html: `<div><div class="title-box">RTSP Input</div><div class="box"><input type="text" df-url placeholder="rtsp://..." /></div></div>`,
            data: { url: '' },
            // ...
        });

        editor.registerNode('capture-frame', {
            html: `<div><div class="title-box">Capture Frame</div><div class="box"><button onclick="captureFrame(this)">Capture Now</button><div class="captured-image" style="display: none;"><img src="" /></div></div></div>`,
            data: {},
            // ...
        });

        editor.registerNode('display-image', {
            html: `<div>Display Image</div>`,
            data: {},
            // ...
        });
    }

    function setupDragAndDrop() {
        // Setup native drag and drop.
        var draggableElements = document.querySelectorAll('.draggable');

        draggableElements.forEach(function (element) {
            element.addEventListener('dragstart', function (e) {
                e.dataTransfer.setData('text/plain', element.getAttribute('data-node'));
                e.dataTransfer.effectAllowed = 'copy';
            });
        });

        var drawFlowElement = document.getElementById('drawflow');
        // Your drag and drop logic here...
    }

    // This function needs to be global so the inline 'onclick' can find it.
    window.captureFrame = function (button) {
        const nodeElement = button.closest('.drawflow-node');
        const nodeId = nodeElement.id.replace('node-', '');
        const node = editor.getNodeFromId(nodeId);

        if (node.inputs.input_1 && node.inputs.input_1.connections.length > 0) {
            const connection = node.inputs.input_1.connections[0];
            const rtspNode = editor.getNodeFromId(connection.node);
            if (rtspNode && rtspNode.name === 'rtsp-input') {
                const rtspUrl = rtspNode.data.url;
                queueFrameCapture(rtspUrl, nodeElement);
            }
        } else {
            alert('Please connect an RTSP Input node.');
        }
    };

    // --- START THE APPLICATION ---
    initialize();
});