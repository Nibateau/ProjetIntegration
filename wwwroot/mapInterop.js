window.mapInterop = {
    initMap: function (elementId, latitude, longitude, zoomLevel) {
        // 1. Guard against missing Leaflet library
        if (typeof L === 'undefined') {
            console.error('Leaflet library (L) is not loaded yet.');
            return;
        }

        // 2. Guard against missing DOM element
        var element = document.getElementById(elementId);
        if (!element) {
            console.warn('Map container element not found:', elementId);
            return;
        }

        // 3. Clear existing Leaflet instance if container was reused
        if (element._leaflet_id) {
            element._leaflet_id = null;
        }

        try {
            // Initialize map
            var map = L.map(elementId).setView([latitude, longitude], zoomLevel);

            // Add tile layer
            L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
                maxZoom: 19,
                attribution: '&copy; <a href="http://www.openstreetmap.org/copyright">OpenStreetMap</a>'
            }).addTo(map);

            // Add initial marker
            L.marker([latitude, longitude]).addTo(map)
                .bindPopup('Target Location')
                .openPopup();

            return map;
        } catch (err) {
            console.error('Error initializing Leaflet map:', err);
        }
    }
};