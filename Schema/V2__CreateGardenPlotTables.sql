DO $$
BEGIN
	IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'subsection_type') THEN
		RAISE NOTICE 'The subsection_type table already exists. Skipping V2__CreateGardenPlotTables.sql migration.';
	ELSE
		-- Create the table for subsection types and insert initial values.
		CREATE TABLE subsection_type (
			id INT PRIMARY KEY,
			name TEXT NOT NULL UNIQUE,
			description TEXT NOT NULL,
			created TIMESTAMP NOT NULL DEFAULT NOW(),
			updated TIMESTAMP NOT NULL DEFAULT NOW()
		);

		COMMENT ON TABLE subsection_type IS 'Table to store the different types of areas that can exist within garden plots (e.g., walkways, grass, raised beds, ponds).';

		COMMENT ON COLUMN subsection_type.id IS 'Primary key for the subsection_type table.';
		COMMENT ON COLUMN subsection_type.name IS 'The display name of the subsection type (e.g., "Walkway", "Raised Bed").';
		COMMENT ON COLUMN subsection_type.description IS 'Full description of the subsection type with examples and characteristics.';
		COMMENT ON COLUMN subsection_type.created IS 'UTC timestamp of when the row was created.';
		COMMENT ON COLUMN subsection_type.updated IS 'UTC timestamp of when the row was last updated.';

		INSERT INTO subsection_type (id, name, description) VALUES
			(1, 'Walkway', 'A path or pathway through the garden for walking. Typically made of stone, gravel, wood, or paved materials.'),
			(2, 'Grass', 'A lawn or grassy area providing open green space in the garden.'),
			(3, 'Dirt', 'An unpaved ground area with bare soil or mulch, suitable for planting or decoration.'),
			(4, 'Raised Bed', 'An elevated planting container typically made of wood, stone, or brick, used for growing vegetables, herbs, or flowers.'),
			(5, 'Pond', 'A small body of water, either natural or artificial, often containing aquatic plants and sometimes fish.'),
			(6, 'Mulch Bed', 'An area covered with mulch material to suppress weeds, retain moisture, and improve soil health.'),
			(7, 'Deck/Patio', 'A hardscaped flat area suitable for outdoor seating and entertaining, made of wood, stone, concrete, or composite materials.'),
			(8, 'Perimeter Border', 'A narrow strip along the edge of the garden to define boundaries, often planted with shrubs or ornamental plants.'),
			(9, 'Mulch Walkway', 'Similar to a walkway but covered with organic mulch material such as wood chips or bark. Provides a natural walking surface while retaining moisture.'),
			(10, 'Gravel Path', 'A pathway surfaced with loose stones or gravel that drains well and provides traction for feet.'),
			(11, 'Stepping Stone Path', 'A pathway created by individual stones placed at intervals across grass, dirt, or mulch areas.');

		-- Create the table for garden plots (locations).
		CREATE TABLE garden_plot (
			id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
			name TEXT NOT NULL UNIQUE,
			total_area_sqft DECIMAL(10,2),
			true_north_degrees DECIMAL(5,2),
			latitude DECIMAL(9,6),
			longitude DECIMAL(9,6),
			notes TEXT,
			description TEXT,
			created TIMESTAMP NOT NULL DEFAULT NOW(),
			updated TIMESTAMP NOT NULL DEFAULT NOW()
		);

		COMMENT ON TABLE garden_plot IS 'Table to store various garden locations such as backyard, front yard, main garden, etc. Each location is identified by GPS coordinates and a reference direction for true north.';

		COMMENT ON COLUMN garden_plot.id IS 'Primary key for the garden_plot table using UUID.';
		COMMENT ON COLUMN garden_plot.name IS 'The display name of the garden plot location (e.g., "Backyard", "Front Garden").';
		COMMENT ON COLUMN garden_plot.total_area_sqft IS 'Total area size of the garden plot in square feet. Use NULL if not precisely known.';
		COMMENT ON COLUMN garden_plot.true_north_degrees IS 'The angle (in degrees, 0-360) from true north to reference direction for orienting the garden layout. Example: 0° = true north is straight up on maps, 90° = east, 180° = south.';
		COMMENT ON COLUMN garden_plot.latitude IS 'GPS latitude coordinate in decimal degrees (positive = northern hemisphere).';
		COMMENT ON COLUMN garden_plot.longitude IS 'GPS longitude coordinate in decimal degrees (positive = east of prime meridian).';
		COMMENT ON COLUMN garden_plot.notes IS 'User-editable notes about this garden plot location.';
		COMMENT ON COLUMN garden_plot.description IS 'User-editable description of this garden plot location and its characteristics.';
		COMMENT ON COLUMN garden_plot.created IS 'UTC timestamp of when the row was created.';
		COMMENT ON COLUMN garden_plot.updated IS 'UTC timestamp of when the row was last updated.';

		-- Create the table for subsections (individual areas within garden plots).
		CREATE TABLE subsection (
			id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
			garden_plot_id_preferred uuid NOT NULL,
			subsection_type_id INT NOT NULL,
			name TEXT NOT NULL,
			geometry TEXT NOT NULL,
			area_sqft DECIMAL(10,2),
			notes TEXT,
			description TEXT,
			created TIMESTAMP NOT NULL DEFAULT NOW(),
			updated TIMESTAMP NOT NULL DEFAULT NOW()
		);

		COMMENT ON TABLE subsection IS 'Table to store individual areas or sections within garden plots. Each subsection can have a complex polygonal geometry defining its precise placement.';

		COMMENT ON COLUMN subsection.id IS 'Primary key for the subsection table using UUID.';
		COMMENT ON COLUMN subsection.garden_plot_id_preferred IS 
			'Foreign key to the garden_plot table indicating which garden plot location this subsection belongs to. CASCADE DELETE ensures subsections are removed when a plot is deleted.';
		COMMENT ON COLUMN subsection.subsection_type_id IS 'Foreign key to the subsection_type table indicating the type of area (e.g., Walkway, Raised Bed).';
		COMMENT ON COLUMN subsection.name IS 'A descriptive name for this specific subsection area (e.g., "Northern Walkway", "East Raised Bed").';
		COMMENT ON COLUMN subsection.geometry IS 
			'Stores the Well-Known Text (WKT) POLYGON geometry representing the precise shape and placement of this subsection within its parent garden plot. Format: POLYGON((x1 y1, x2 y2, x3 y3, x4 y4, x1 y1)). Coordinates should match the same reference system used for latitude/longitude.';
		COMMENT ON COLUMN subsection.area_sqft IS 'Calculated or manually estimated area of this subsection in square feet. NULL if not yet calculated.';
		COMMENT ON COLUMN subsection.notes IS 'User-editable notes about this specific subsection area.';
		COMMENT ON COLUMN subsection.description IS 'User-editable description of this specific subsection area and its purpose.';
		COMMENT ON COLUMN subsection.created IS 'UTC timestamp of when the row was created.';
		COMMENT ON COLUMN subsection.updated IS 'UTC timestamp of when the row was last updated.';

		-- Add foreign key constraint from subsection to garden_plot.
		ALTER TABLE subsection ADD CONSTRAINT fk_subsection__garden_plot_id_preferred 
			FOREIGN KEY(garden_plot_id_preferred) REFERENCES garden_plot(id);

		-- Add foreign key constraint from subsection to subsection_type.
		ALTER TABLE subsection ADD CONSTRAINT fk_subsection__subsection_type_id 
			FOREIGN KEY(subsection_type_id) REFERENCES subsection_type(id);
	END IF;
END $$;
