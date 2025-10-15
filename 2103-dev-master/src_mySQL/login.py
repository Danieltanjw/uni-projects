import MySQLdb.cursors
from flask_mysqldb import MySQL
from flask import session


def validateUser(mysql, bcrypt, cursor, username, password):
    query = """ SELECT * 
                FROM    customer 
                WHERE   cust_email = %s
    """

    # Check if account exists in DB
    cursor = mysql.connection.cursor(cursor)
    cursor.execute(query, [username])
    # Fetch result
    account = cursor.fetchone()
    if account and bcrypt.check_password_hash(account['cust_password'].encode('utf-8'), password.encode('utf-8')):
        session["user"] = account['cust_email']
        session["user_id"] = account['cust_id']
        session['loggedin'] = True
        return True
    else:
        return False


def registerUser(mysql, cursor, userData, profileData):
    checkUserQuery = """ SELECT * 
                         FROM customer 
                         WHERE cust_email = %s
    """

    insertProfileQuery = """  INSERT INTO profile (first_name, last_name, dob, address, postal_code, contact_no) 
                              VALUES (%s, %s, %s, %s, %s, %s)
    """

    insertCustQuery = """ INSERT INTO customer (cust_email, cust_password, profile_id) 
                          VALUES (%s, %s, %s)
    """
    # Check if account exists in DB
    cursor = mysql.connection.cursor(cursor)
    cursor.execute(checkUserQuery, [userData[0]])
    # Fetch result
    account = cursor.fetchone()
    if account:
        return False
    else:
        cursor.execute(insertProfileQuery, (profileData[0], profileData[1],
                                            profileData[2], profileData[3], profileData[4], profileData[5]))

        cursor.execute(
            insertCustQuery, (userData[0], userData[1], cursor.lastrowid))
        mysql.connection.commit()

        return True


def updateProfile(mysql, cursor, profileData):
    query = """ UPDATE profile SET first_name=%s, last_name=%s, 
                    dob=%s, address=%s, postal_code=%s, contact_no=%s 
                WHERE profile_id=%s
    """

    profileID = session["profile_id"]
    cursor = mysql.connection.cursor(cursor)
    cursor.execute(query, [profileData[0], profileData[1], profileData[2],
                           profileData[3], profileData[4], profileData[5], profileID])
    mysql.connection.commit()
    return True


def getUserProfile(mysql, cursor):
    query = """ SELECT * 
                FROM    customer c, 
                        profile p 
                WHERE   c.profile_id = p.profile_id 
                AND     c.cust_id = "%s";
    """

    userID = session["user_id"]

    cursor = mysql.connection.cursor(cursor)
    cursor.execute(query, [userID])
    userProfile = cursor.fetchone()
    if userProfile:
        session["profile_id"] = userProfile["profile_id"]
        return userProfile
    else:
        return False


def moveToHistory(mysql, cursor):
    insertQuery = """ INSERT INTO res_history (
                        res_history.reservation_id,res_history.start_date,res_history.end_date,
                        res_history.reservation_date,res_history.pax,res_history.price,
                        res_history.cust_id,res_history.hotel_id ) 
                            (   SELECT reservation.reservation_id,reservation.start_date,reservation.end_date,
                                    reservation.reservation_date,reservation.pax,reservation.price,
                                    reservation.cust_id, reservation.hotel_id 
                                FROM    reservation 
                                WHERE   reservation.end_date < curdate()
                            );
    """

    cursor = mysql.connection.cursor(cursor)
    cursor.execute(insertQuery)
    cursor.execute(
        'SET FOREIGN_KEY_CHECKS=0;')
    cursor.execute(
        'SET SQL_SAFE_UPDATES = 0;')
    cursor.execute(
        'DELETE FROM  reservation WHERE reservation.end_date < curdate();')
    cursor.execute(
        'SET FOREIGN_KEY_CHECKS=1;')
    mysql.connection.commit()
    return True
