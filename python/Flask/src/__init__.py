from flask import Flask
from ..connection import db, Config

def create_app():
    app = Flask(__name__)
    db.init_app(app)
    app.config.from_object(Config)

    @app.get('/')
    def home():
        return{'mensagem':200}

    return app