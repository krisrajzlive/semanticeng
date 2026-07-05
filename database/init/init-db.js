// MongoDB schema + index initialization for the Product Search microservice.
// Mounted into the mongo container at /docker-entrypoint-initdb.d/ so it runs
// automatically on first container start (see docker-compose.yml, Phase 8).
// Mirrors specs/001-product-search-service/data-model.md — the JSON Schema
// validator is a storage-layer backstop for invariants the Application layer
// already enforces (constitution: belt-and-suspenders against races/bypass).

db = db.getSiblingDB("catalog");

db.createCollection("products", {
  validator: {
    $jsonSchema: {
      bsonType: "object",
      required: [
        "name",
        "description",
        "category",
        "price",
        "sku",
        "stockQuantity",
        "tags",
        "createdAt",
        "updatedAt"
      ],
      properties: {
        name: {
          bsonType: "string",
          minLength: 1,
          maxLength: 200,
          description: "required, non-empty, max 200 chars"
        },
        description: {
          bsonType: "string",
          minLength: 1,
          maxLength: 2000,
          description: "required, non-empty, max 2000 chars"
        },
        category: {
          bsonType: "string",
          minLength: 1,
          description: "required, non-empty, flat (no hierarchy) per spec Assumptions"
        },
        price: {
          bsonType: ["double", "decimal", "int", "long"],
          minimum: 0,
          description: "required, MUST be >= 0 (FR-012)"
        },
        sku: {
          bsonType: "string",
          minLength: 1,
          description: "required, non-empty; uniqueness enforced by a unique index, not this validator"
        },
        stockQuantity: {
          bsonType: ["int", "long"],
          minimum: 0,
          description: "required, MUST be >= 0 (FR-012)"
        },
        tags: {
          bsonType: "array",
          items: { bsonType: "string" },
          description: "optional list of free-text keywords used in keyword search (FR-007); defaults to []"
        },
        createdAt: {
          bsonType: "date",
          description: "system-assigned on create; immutable (FR-013)"
        },
        updatedAt: {
          bsonType: "date",
          description: "system-assigned on create and every update (FR-013)"
        }
      }
    }
  },
  validationLevel: "strict",
  validationAction: "error"
});

// Unique index on Sku — enforces FR-002 at the storage layer.
db.products.createIndex({ sku: 1 }, { unique: true, name: "uniq_sku" });

// Text index on Name, Description, Tags — backs FR-007 keyword search.
db.products.createIndex(
  { name: "text", description: "text", tags: "text" },
  { name: "text_search_name_description_tags" }
);

// Compound index on Category + Price — backs FR-008 filter performance at the
// SC-003 scale target (10,000+ products).
db.products.createIndex({ category: 1, price: 1 }, { name: "category_price" });

print("catalog.products initialized: schema validator + 3 indexes created.");
