window.mapInterop = {
    downloadCsv: function (fileName, content) {
        var blob = new Blob([content], { type: 'text/csv;charset=utf-8' });
        var url = URL.createObjectURL(blob);
        var link = document.createElement('a');

        link.href = url;
        link.download = fileName;
        link.click();

        setTimeout(function () {
            URL.revokeObjectURL(url);
        }, 0);
    },
    initMap: function (elementId, latitude, longitude, zoomLevel, options) {
        if (typeof L === 'undefined') return;

        var element = document.getElementById(elementId);
        if (!element) return;

        if (element._leaflet_id) {
            element._leaflet_id = null;
        }

        try {
            var mapConfig = {
                center: [latitude, longitude],
                zoom: zoomLevel,
                minZoom: options ? options.minZoom : 1,
                maxZoom: 19
            };

            if (options && options.bounds) {
                var southWest = L.latLng(options.bounds.southLat, options.bounds.westLng);
                var northEast = L.latLng(options.bounds.northLat, options.bounds.eastLng);
                mapConfig.maxBounds = L.latLngBounds(southWest, northEast);
                mapConfig.maxBoundsViscosity = 1.0;
            }

            var map = L.map(elementId, mapConfig);

            L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
                maxZoom: 19,
                attribution: '&copy; OpenStreetMap'
            }).addTo(map);

            var message = (options && options.popupText) ? options.popupText : 'Target Location';

            // Place marker at the resolved coordinates
            L.marker([latitude, longitude])
                .addTo(map)
                .bindPopup(message)
                .openPopup();

            // Force Leaflet to recalculate container size & recenter view
            setTimeout(function () {
                map.invalidateSize();
                map.setView([latitude, longitude], zoomLevel);
            }, 100);

            return map;
        } catch (err) {
            console.error('Error initializing Leaflet map:', err);
        }
    }
};