from wtforms import Form, StringField, TextAreaField, PasswordField, validators, IntegerField, DateField
from flask_wtf import Form
from flask import session
from flask_pymongo import PyMongo
from bson.objectid import ObjectId

class ProcessPayment(Form):
    cardname = StringField('Name on Card', [validators.DataRequired(), validators.length(min=1, max=30)])
    cardnumber = IntegerField('16 digit card number', [validators.DataRequired(), validators.NumberRange(min=16)])
    cardexpiry = DateField('Expiry Date YYYY/MM', format='%Y-%m')
    cvv = IntegerField('CVV', [validators.DataRequired(), validators.NumberRange(min=3)])

def addtoReservations(mongo,startdate,enddate,resdate,pax,price,hotelid,roomid):
    userID = ObjectId(session["user_id"])
    mongo.db.customers.update({'_id': ObjectId(userID)},                                       {
    '$push': {
        "reservations": {
            "_id": ObjectId(),
            "start_date": startdate,
            'end_date': enddate,
            'reservation_date': resdate,
            'pax': pax,
            'price': price,
            'hotel_id': ObjectId(hotelid),
            'room_ids': [ObjectId(roomid)]
        }
    }
    })
