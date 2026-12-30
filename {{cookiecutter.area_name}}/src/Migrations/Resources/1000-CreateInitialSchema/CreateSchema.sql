{%- set ns = cookiecutter.company_name ~ "." ~ cookiecutter.area_name -%}
{%- set d = cookiecutter.domain_name -%}
{%- set e = cookiecutter.entity_name -%}
{%- set v = cookiecutter.__entity_camel -%}
{%- set db = cookiecutter.database_name -%}
CREATE SCHEMA IF NOT EXISTS {{d|lower}};

CREATE TABLE IF NOT EXISTS {{d|lower}}.{{e|lower}}
(
    id          UUID PRIMARY KEY,
    name        TEXT NOT NULL,
    description TEXT,
    created_at  TIMESTAMP WITH TIME ZONE NOT NULL
);
{%- if cookiecutter.include_audit %}

CREATE TABLE IF NOT EXISTS {{d|lower}}.{{e|lower}}_audit
(
    id         UUID PRIMARY KEY,
    {{e|lower}}_id   UUID NOT NULL,
    action     TEXT NOT NULL,
    changed_by TEXT,
    changed_at TIMESTAMP WITH TIME ZONE NOT NULL,
    data       JSONB NOT NULL
);

CREATE INDEX IF NOT EXISTS {{e|lower}}_audit_{{e|lower}}_id ON {{d|lower}}.{{e|lower}}_audit ({{e|lower}}_id, changed_at);
{%- endif %}
